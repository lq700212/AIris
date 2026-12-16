# AutoDL 云 GPU 部署视觉检测模型（AIris POC 操作指南）

> **定位**：`AIris落地指南.md` **§2.9.7「云 GPU 做 POC（推荐路径）」的可照抄操作版**。
> **目标**：在一台租来的 4090 上跑起 Qwen3-VL-8B 的 OpenAI 兼容推理服务，让本机 AIris
> 引擎页「探活在线 → 出框 → ROI-IoU 判定」整条链路跑通，并拿到三个数：
> **真实单帧延迟、10 类零件检出率、批量吞吐**。
>
> **红线（先读）**：
> 1. 云端 API 只能做 **POC 对照组**，出货形态必须本地服务（落地指南 §2.9.7 第 4 条）；
> 2. 工件照片上传云端前，确认客户保密要求（涉密产线禁止上云）；
> 3. 检测框**永不显示置信度**——模型无置信度输出，判定只走 ROI-IoU 几何规则（AGENTS.md 铁律 12）。

---

## 0. 一分钟版（TL;DR）

| 步骤 | 做什么 | 在哪做 |
|---|---|---|
| 1 | 租 **RTX 4090 24GB**，镜像选 **PyTorch 2.8.0 / CUDA 12.8 / Python 3.12** | AutoDL 算力市场 |
| 2 | `pip install -U "vllm>=0.11.0" modelscope` | 云实例终端 |
| 3 | ModelScope 下载 `Qwen/Qwen3-VL-8B-Instruct` 到 `/root/autodl-tmp/models/` | 云实例终端 |
| 4 | `vllm serve ... --host 0.0.0.0 --port 6006 --enforce-eager` | 云实例终端 |
| 5 | 打通网络：**SSH 隧道（推荐）** 或 AutoDL「自定义服务」https 域名 | 本机 Windows |
| 6 | AIris 引擎页：协议 `openai` / 地址 / 模型名 `qwen3-vl-8b` / 超时 `30000` | 本机 AIris |
| 7 | 验收：探活 → 合成图坐标 → 真实照片检出率 | 两边都做 |

**要装什么软件**（回答"需要安装什么"）：

| 位置 | 要装 | 说明 |
|---|---|---|
| 云实例 | `vllm`、`modelscope` 两个 pip 包 | Python / CUDA / PyTorch / 驱动全部镜像自带，**不用装 Docker、不用装驱动** |
| 本机 Windows | **什么都不用装** | AIris 已有；SSH 隧道用 Win10/11 自带 OpenSSH；浏览器即 curl 验证 |

---

## 1. 租实例（选卡 / 镜像 / 计费）

### 1.1 注册与选卡

1. 注册 [AutoDL](https://www.autodl.com)（手机号/微信），充值；
2. **算力市场** → 选地区 → 选 **RTX 4090 24GB**（约 ¥1.5~2.5/小时，以实时价为准）；
3. 显存门槛对照（落地指南 §2.9.2）：
   - **Qwen3-VL-8B BF16 ≈ 17GB** → 4090 24GB 单卡可跑（batch=1）；
   - Qwen2.5-VL-7B BF16 ≈ 15GB → 24GB 更宽裕，**grounding 更成熟，作为备选**；
   - Qwen3-VL-4B BF16 ≈ 8GB → 想留大余量或多开时选。

> ⚠️ 不要选 16GB 卡（4060 Ti 16G / 5070 Ti 16G）跑 8B BF16——OOM 起不来；
> 16GB 卡要跑 8B 必须换官方 FP8 权重（`Qwen3-VL-8B-Instruct-FP8`，需 Ada+ 架构）。

### 1.2 镜像与数据盘

- 基础镜像：**PyTorch 2.8.0 / Python 3.12 / CUDA 12.8**（名字以镜像列表为准，≥2.6 即可）；
- **数据盘 `/root/autodl-tmp` 50GB 免费**——模型放这里（系统盘 30GB 放不下 17GB 权重）；
- 学术加速 `source /etc/network_turbo` **只在拉 GitHub/HuggingFace 时临时开**，
  `pip install` 时关掉（会破坏 AutoDL 内网镜像源，引发哈希校验失败）。

### 1.3 计费策略（省钱关键）

| 操作 | 计费 | 说明 |
|---|---|---|
| 开机（有卡） | 按小时计 GPU 费 | 起服务/跑测试才开 |
| **无卡模式** | **约 ¥0.1/小时** | 装环境、下模型、改脚本时用（关机状态点「开机（无卡模式）」） |
| 关机 | GPU 不计费 | 数据盘保留，**下次开机服务进程不保留，要重跑启动脚本** |
| 释放实例 | 免费 | **数据盘清空**——释放前把测试照片/结果拷回本地 |

---

## 2. 云上装软件（两个 pip 包）

连接实例：控制台「JupyterLab」或「SSH 登录」（地址/端口/密码都在实例详情页）。

```bash
# 1) 确认 GPU 与驱动（应输出 4090 和 CUDA Version ≥12.4）
nvidia-smi

# 2) 装推理服务与模型下载器（AutoDL 内网 pip 源已配好，直接装）
#    ⚠️ 装包时不要开学术加速（source /etc/network_turbo 会破坏内网源）
pip install -U "vllm>=0.11.0" modelscope

# 3) 验证版本（Qwen3-VL 要求 vLLM ≥ 0.11.0，旧版报 unknown model）
python -c "import vllm; print(vllm.__version__)"
```

> **版本坑**：vLLM 太新（如 0.21+）对 CUDA 版本要求可能高于镜像，报
> `SM xx requires CUDA >= ...` 时降一档：`pip install "vllm==0.11.*"`。
> 4090 是 Ada（SM 8.9），不存在 Blackwell 的 SM 12 门槛，兼容面宽。

---

## 3. 下载模型（ModelScope，国内直连）

```bash
# Qwen3-VL-8B-Instruct（BF16 约 17GB，4090 24GB 首选）
modelscope download --model Qwen/Qwen3-VL-8B-Instruct \
  --local_dir /root/autodl-tmp/models/Qwen3-VL-8B-Instruct

# 备选：Qwen2.5-VL-7B-Instruct（约 15GB，grounding 成熟，vLLM 兼容性最好）
# modelscope download --model Qwen/Qwen2.5-VL-7B-Instruct \
#   --local_dir /root/autodl-tmp/models/Qwen2.5-VL-7B-Instruct

# 备选：Qwen3-VL-4B-Instruct（约 8GB，显存宽裕/多开时用）
# modelscope download --model Qwen/Qwen3-VL-4B-Instruct \
#   --local_dir /root/autodl-tmp/models/Qwen3-VL-4B-Instruct
```

- 17GB 按 AutoDL 内网速度约 **10~40 分钟**；下载期间用无卡模式即可；
- 下载完确认：`ls -lh /root/autodl-tmp/models/Qwen3-VL-8B-Instruct`（应有 `*.safetensors` 若干 + `config.json`）。

---

## 4. 启动 vLLM 服务（端口 6006 是硬要求）

### 4.1 启动命令

```bash
vllm serve /root/autodl-tmp/models/Qwen3-VL-8B-Instruct \
  --served-model-name qwen3-vl-8b \
  --host 0.0.0.0 --port 6006 \
  --limit-mm-per-prompt image=1 \
  --max-model-len 16384 \
  --enforce-eager \
  --gpu-memory-utilization 0.92
```

**每个参数为什么这么写**：

| 参数 | 为什么 |
|---|---|
| `--host 0.0.0.0 --port 6006` | **AutoDL 只把 6006 端口映射到公网**；绑 127.0.0.1 或默认 8000 = 外部永远连不上 |
| `--served-model-name qwen3-vl-8b` | AIris 请求里的 `model` 字段必须与它**逐字一致**，否则 vLLM 回 404 model not exist |
| `--limit-mm-per-prompt image=1` | AIris 每帧 1 张图；限制后显存/调度更稳 |
| `--max-model-len 16384` | 5MP 帧（2592×1944）视觉 token 约 6000+，8192 会顶满；16384 留足 prompt+输出余量 |
| **`--enforce-eager`** | **规避 vLLM 编译模式下 Qwen3-VL bbox 系统性上移约 14% 的社区 bug**（落地指南 §2.7 坑位表）——对 ROI-IoU 判定是致命的，POC 阶段坐标正确性优先 |
| `--gpu-memory-utilization 0.92` | 24GB 卡 17GB 权重 + KV cache，留 8% 给系统 |

### 4.2 启动成功的标志

日志出现类似：

```
INFO:     Application startup complete.
INFO:     Uvicorn running on http://0.0.0.0:6006 (Press CTRL+C to quit)
```

然后在**实例内**自测（任何终端）：

```bash
# 探活（AIris 探活打的就是这个端点）
curl -s http://127.0.0.1:6006/v1/models

# 应返回 {"object":"list","data":[{"id":"qwen3-vl-8b",...}]}
```

> 起服务慢（模型加载 1~3 分钟）属正常；`nvidia-smi` 看到 python 进程占 ~18GB 即加载完成。

### 4.3 写一个开机启动脚本（关机后省事）

```bash
cat > /root/start_vllm.sh <<'EOF'
#!/bin/bash
# AIris POC 推理服务启动脚本（每次开机后执行一次：bash /root/start_vllm.sh）
pkill -f "vllm serve" 2>/dev/null; sleep 3   # 清残留进程，防显存没释放
vllm serve /root/autodl-tmp/models/Qwen3-VL-8B-Instruct \
  --served-model-name qwen3-vl-8b \
  --host 0.0.0.0 --port 6006 \
  --limit-mm-per-prompt image=1 \
  --max-model-len 16384 \
  --enforce-eager \
  --gpu-memory-utilization 0.92
EOF
chmod +x /root/start_vllm.sh
```

建议放 `tmux` 里跑（关掉网页终端服务不死）：`tmux new -s vllm` → `bash /root/start_vllm.sh`。

---

## 5. 打通网络（二选一）

### 方案 A：SSH 隧道（**推荐**，无请求体限制、探活延迟低）

AutoDL 实例没有独立公网 IP；本机 Windows 用自带 OpenSSH 建隧道（**不用装任何软件**）：

```powershell
# 参数全部照抄控制台「SSH 登录」里的：端口、地址
# -L 6006:127.0.0.1:6006 = 本机 6006 → 云端 6006
ssh -p 38612 root@region-1.autodl.com -L 6006:127.0.0.1:6006 -N
```

- 首次连接输 `yes` + 实例密码；**保持这个窗口不关**（关了隧道就断）；
- 验证：本机浏览器打开 `http://127.0.0.1:6006/v1/models` 能看到 JSON；
- AIris 服务地址填 **`http://127.0.0.1:6006`**；
- 本机 6006 被占用（连接报 `bind: Address already in use`）就换本地端口：
  `-L 6007:127.0.0.1:6006`，AIris 地址相应改 `http://127.0.0.1:6007`。

### 方案 B：AutoDL「自定义服务」https 域名（简单，但有反代限制）

控制台实例页 →「自定义服务」→ 得到形如
`https://u123456-abc123.westX.gpuhub.com:8443` 的地址（**以控制台显示为准**）。

- AIris 服务地址填这个 https 地址（不带路径）；项目 net472 已强制 TLS1.2，https 可用；
- ⚠️ 已知风险：反代对**请求体大小**有限制，5MP JPEG base64 后约 1~2MB，
  遇 `HTTP 413` / 502 就是被限流了 → **换方案 A 的 SSH 隧道**；
- ⚠️ 反代增加往返延迟，AIris 探活上限 3s，公网抖动时探活会失败（隧道更稳）。

---

## 6. AIris 引擎页配置（本机）

启动 `00_ExeBuild\AIris.WPF.exe` → 引擎页 → 选中对应卡（或「＋ 添加引擎」新建一张）：

| 界面字段 | 填什么 | 为什么 |
|---|---|---|
| 推理协议 | **`openai`** | vLLM 的 `/v1/chat/completions` 兼容口 |
| HTTP 推理服务地址 | `http://127.0.0.1:6006`（隧道）或 `https://uXXXX.westX.gpuhub.com:8443`（自定义服务） | 不带 `/v1`，传输层自己拼端点 |
| 服务模型名 | **`qwen3-vl-8b`** | 必须 = vLLM `--served-model-name`，逐字一致 |
| API Key | 留空 | vLLM 无鉴权 |
| 超时 | **`30000`** | 云端 8B + 5MP 图首帧可能 2~5s；默认 5000 会间歇降级。稳定后可回调到 10000 |

配置完点「测试连接」→ 出现 **「探活在线（xx ms）」** 即通。
失败时看就地胶囊原因：`HTTP 404`=模型名不一致 / `超时`=隧道断或服务未起 / `服务不可达`=端口/地址错。

然后点「切换到此引擎」→ 确认 → 引擎页状态变「已加载」，监控台右上引擎标签变 `qwen3-vl-8b`。

---

## 7. 验收测试（三层，全过才算接上）

### 7.1 第一层：合成图坐标验收（**必做，防 bbox 偏移 bug**）

在**云实例**上跑（验证服务端出框坐标是否正确，与 AIris 无关）：

```bash
pip install pillow requests   # 镜像一般自带，缺了再装
python3 - <<'EOF'
# 坐标验收：800x600 白底画红矩形 (100,150)-(300,350)
# 期望归一化框 ≈ [125,250,375,583]（0~1000 口径），误差 ≤30（3%）
import base64, json, requests
from PIL import Image, ImageDraw

img = Image.new("RGB", (800, 600), "white")
ImageDraw.Draw(img).rectangle([100, 150, 300, 350], fill="red")
img.save("/tmp/coord_test.jpg", quality=90)

b64 = base64.b64encode(open("/tmp/coord_test.jpg", "rb").read()).decode()
prompt = ('Detect the following targets in the image: 红色矩形.\n'
          'Output ONLY a JSON array, no markdown, no explanation: '
          '[{"bbox_2d":[x1,y1,x2,y2],"label":"name"}]. '
          'Coordinates are normalized to a 0~1000 grid over the full image (top-left origin). '
          'The label must be the target name exactly as given.')

r = requests.post("http://127.0.0.1:6006/v1/chat/completions", json={
    "model": "qwen3-vl-8b",
    "max_tokens": 1024,
    "messages": [{"role": "user", "content": [
        {"type": "image_url", "image_url": {"url": "data:image/jpeg;base64," + b64}},
        {"type": "text", "text": prompt},
    ]}],
}, timeout=180)
print(r.json()["choices"][0]["message"]["content"])
EOF
```

- 输出 `[{"bbox_2d":[125,250,375,583],"label":"红色矩形"}]`（±30）= **坐标正常，可以进 AIris**；
- 若 y 整体偏小（框上移）、或数值像像素而非 0~1000 = **坐标口径不对**：
  先确认 `--enforce-eager` 已加；仍不对就换 `Qwen2.5-VL-7B-Instruct`（grounding 更稳）。

### 7.2 第二层：AIris 链路验收（照抄落地指南 §2.5 清单）

> ⚠️ 监控台跑真实引擎**需要真实相机**（设备页配 RTSP / 海康 GigE）：顶栏「Mock 数据」开关
> 会**同时**切相机和引擎，无法组合「Mock 相机 + 真实引擎」。没有相机时，
> 用 §7.3 的批量脚本验证模型效果，AIris 链路等有相机再接。

1. 监控台启动检测 → 单帧耗时显示**真实推理耗时**（非 0ms）；
2. 运行日志出现 `[Qwen3-VL-8B] openai 协议探活 http://127.0.0.1:6006 → 在线（xx ms）`；
3. 画面出框，框的 label 与当前工步 `ExpectedPart` 一致，ROI-IoU 判定正常推进工步；
4. 故意停掉云端服务（Ctrl+C）→ 信息行「未接入 · 检测暂停（不出框）」，日志 5s 节流不刷屏；
5. 审计页记录 `EngineName` 如实写 `Qwen3-VL-8B`（不是 Mock）。

### 7.3 第三层：检出率实测（POC 核心产出，落地指南 §3.1 第 2 项）

1. 把工厂真实工件照片（10 类典型零件：大件/小螺丝/反光件/相似件/对称件）传到
   `/root/autodl-tmp/test_imgs/`（JupyterLab 拖拽上传，或本机 scp 批量传）：

```powershell
# 本机 PowerShell（端口/地址照抄控制台「SSH 登录」）
scp -P 38612 -r .\test_imgs root@region-1.autodl.com:/root/autodl-tmp/test_imgs
```

2. 用下面的脚本批量跑，产出 `result.csv`（每张图：框数/标签/延迟/原始回包）：

```bash
cat > /root/batch_test.py <<'EOF'
# 批量检出率测试：遍历目录下所有 jpg/png，逐张调 vLLM，输出 CSV
import base64, csv, glob, os, time, requests

SERVER = "http://127.0.0.1:6006"
MODEL = "qwen3-vl-8b"
PROMPTS = "金属垫板; 散热器; M3 盘头螺丝"   # ← 改成你的零件清单（中文，用 ; 分隔）
PROMPT = ('Detect the following targets in the image: ' + PROMPTS + '.\n'
          'If a target name is Chinese, also consider its common English equivalent. '
          'Output ONLY a JSON array, no markdown, no explanation: '
          '[{"bbox_2d":[x1,y1,x2,y2],"label":"name"}]. '
          'Coordinates are normalized to a 0~1000 grid over the full image (top-left origin). '
          'The label must be the target name exactly as given.')

rows = []
for path in sorted(glob.glob("/root/autodl-tmp/test_imgs/*")):
    if not path.lower().endswith((".jpg", ".jpeg", ".png")):
        continue
    b64 = base64.b64encode(open(path, "rb").read()).decode()
    t0 = time.time()
    try:
        r = requests.post(SERVER + "/v1/chat/completions", json={
            "model": MODEL, "max_tokens": 1024,
            "messages": [{"role": "user", "content": [
                {"type": "image_url", "image_url": {"url": "data:image/jpeg;base64," + b64}},
                {"type": "text", "text": PROMPT}]}],
        }, timeout=180)
        content = r.json()["choices"][0]["message"]["content"]
        ms = int((time.time() - t0) * 1000)
    except Exception as e:
        content, ms = "ERROR: " + str(e), int((time.time() - t0) * 1000)
    rows.append({"file": os.path.basename(path), "ms": ms, "content": content})
    print(os.path.basename(path), ms, "ms", content[:120])

with open("/root/autodl-tmp/result.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.DictWriter(f, fieldnames=["file", "ms", "content"])
    w.writeheader(); w.writerows(rows)
print("done ->", len(rows), "rows")
EOF
python3 /root/batch_test.py
```

3. 把 `result.csv` 拷回本机（`scp -P 38612 root@region-1.autodl.com:/root/autodl-tmp/result.csv .`），
   人工核对每张图的框与标签，统计：
   - **检出率** = 该检出的零件被框到的比例（按类别）；
   - **误检数** = 框到了不存在目标的次数；
   - **单帧延迟** P50/P95；
4. 判定标准由产线共同定（落地指南 §3.1 第 2 项：未过不承诺交付）。

> 也可以用 AIris 监控台直接跑真实相机画面——但"10 类零件 × 每类多张"的统计口径，
> 用上面的批量脚本更可控。

---

## 8. 坑位表（按踩坑概率排序）

| # | 坑 | 表现 | 对策 |
|---|---|---|---|
| 1 | 端口不对 | 自定义服务/隧道打开超时、502 | vLLM 必须 `--host 0.0.0.0 --port 6006`（AutoDL 只映射 6006） |
| 2 | 模型名不一致 | AIris 探活 HTTP 404 `model does not exist` | `--served-model-name` 与引擎页「服务模型名」逐字一致 |
| 3 | **bbox 整体上移约 14%** | 框总偏上、ROI-IoU 全灭 | 加 `--enforce-eager`；合成图先验（§7.1） |
| 4 | 探活失败但服务正常 | 引擎页「不可达」 | 探活上限 3s，公网抖动 → 换 SSH 隧道 |
| 5 | 请求体过大 | HTTP 413 / 502 | 自定义服务反代限流 → 换 SSH 隧道 |
| 6 | 首帧超时 | 第一次检测降级、之后正常 | 超时设 30000；切换后先跑一帧预热 |
| 7 | 关机后连不上 | 重开机隧道通但 502 | 服务进程不保留，重跑 `bash /root/start_vllm.sh` |
| 8 | 显存 OOM | 启动即报 `No available memory` | 先 `pkill -f vllm && sleep 3`；仍 OOM 换 7B 或降 `--gpu-memory-utilization` |
| 9 | 单帧 3~5s 太慢 | 监控台延迟高 | 5MP 图视觉 token 多：`--mm-processor-kwargs '{"max_pixels":1284505}'` 压到 ~1280×1000（牺牲小目标精度） |
| 10 | HF 下载卡住 | `modelscope` 正常但 HF 超时 | 只用 ModelScope；GitHub/HF 临时 `source /etc/network_turbo` |
| 11 | pip 哈希校验失败 | 装包报 hash mismatch | 装包前 `unset http_proxy https_proxy`（学术加速与内网源冲突） |
| 12 | max_model_len 超限 | 400 `maximum context length` | `--max-model-len 16384` 或压 `max_pixels` |

---

## 9. 费用参考（2026-12 口径，以算力市场实时价为准）

| 项目 | 价格 | 说明 |
|---|---|---|
| RTX 4090 24GB | 约 ¥1.5~2.5/小时 | 部署 + 一天测试 ≈ ¥20~40 |
| 无卡模式 | 约 ¥0.1/小时 | 下模型/改脚本用，省 90%+ |
| 数据盘 | 50GB 免费 | 模型 + 测试图放这里 |

**节奏建议**：无卡模式完成「装包 + 下模型 + 写脚本」→ 开机 30 分钟起服务跑通链路 →
关机；正式测试日再开机集中跑检出率。

---

## 10. 与落地指南的对应关系

| 本文 | 落地指南对应 |
|---|---|
| 显存门槛/选卡 | §2.9.2 引擎卡显存门槛 |
| 部署形态（vLLM 为什么） | §2.9.3 部署形态选型 |
| 端口/隧道/自定义服务 | §2.9.7 云 GPU 做 POC |
| 引擎页字段 | §2.4 配置项对照 |
| 验收清单 | §2.5 接入步骤 |
| bbox 偏移/超时坑 | §2.7 已知坑 |
| 检出率测试 | §3.1 第 2 项 POC 检出率实测 |
