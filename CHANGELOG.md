# AIris（AI 智瞳）CHANGELOG

> 版本史：最新在顶部。commit 前同轮工作只追加 `###` 小节不加版本号。

## V0.1.27（2026-12-31）Kaleidoscope 库升级 V2.11.19 + 深浅主题切换动效适配最新揭示链路

### Kaleidoscope 库升级（`ThirdParty/Kaleidoscope` 指针 `eadc33a → 46e9f57`）

- 库 V2.11.17 → V2.11.19（2 个提交）：
  - **V2.11.18**：`KxThemeRevealTransition` 双按钮 stage 按揭示权重混合（旧：旧快照底色 + 旧
    前景色；新：新快照底色 + 新前景色，均同步真实图标 Phase/Radius/RayProgress），收尾改新
    主题终态——修浅→深收尾按钮区残留旧浅色圆盘与衔接生硬；`SampleButtonFill` 改单次矩形
    `CopyPixels`；环带完全在窗口外时 `UpdateRingCore` 早退；收尾驻留 300ms → 120ms 且仅在
    按钮形变 DP 变化时重绘/局部提交；降级 WPF 路径同口径；换肤后 `UpdateLayout()` 保留
    （删掉会导致新快照仍为旧主题、整段揭示播旧图）。
  - **V2.11.19**：新增 `KxThemeRevealTransition.Capture.cs`——旧图优先
    `PrintWindow(PW_RENDERFULLCONTENT=2)` 直抓窗口合成表面（比 RTB 省 20~30ms；仅在窗口
    矩形与 host 物理尺寸/屏幕位置一致且根圆角可确定时采用，四角按圆角椭圆 4×4 超采样重建
    alpha，否则/失败回退 RTB）；新图换肤后表面尚未重呈递仍走 RTB；旧/新快照各复用一块静态
    像素缓冲（消除每次换肤 2×~7.4MB LOH 分配）；揭示节奏（560ms / 按钮形变 0.64s）、公开
    API 与降级路径均不变。

### 深浅切换动效适配（宿主侧）

- **公开 API 零变更、接线保持不变**：`ThemeService.SetDark` 仍调
  `KxThemeRevealTransition.TryPlayForApplication(() => ApplyCore(dark), ResolveRevealAccent, converge: dark)`，
  `MainWindow.OnClosed` 仍调 `KxThemeRevealTransition.CancelCurrent()`，
  `MainViewModel.IsDarkTheme` 双向绑定 / `MainWindow.xaml` 主题钮（库默认 14px、不设
  `IconSize`）不动——V2.11.18/19 的揭示升级全部在库内部完成，宿主换肤入口与按钮形变按新
  库自动生效。
- **捕获条件对位**：AIris 主窗分层透明恒开（`UseLayeredWindow => true`，无边框窗口矩形 =
  `RootShell` 物理尺寸/屏幕位置一致）、根元素是 `Border`（`CornerRadius=16`，最大化由基类
  归零并同步 `Clip`）——满足库 V2.11.19 旧图 PrintWindow 捕获与四角 alpha 重建条件，实测
  走 PrintWindow 快路径；不满足时库自动回退 RTB，不会破坏换肤。
- **注释口径同步**：`ThemeService.cs` 类头换肤动效段更新为最新口径（双 stage 权重混合、
  收尾新主题终态 120ms 驻留、V2.11.19 PrintWindow 旧图捕获 + 四角 alpha 重建 + 快照缓冲
  复用）；`MainWindow.xaml` 头注释补「换肤捕获前提」——以后改根结构/圆角/边框形态须回归
  一次双向换肤动效。

### 验证

- MSBuild 0 error（仅既有 warning）；`00_ExeBuild\Kaleidoscope.UI.dll` FileVersion
  `2.11.19.0`、ProductVersion `2.11.19+46e9f57`。
- 实机（1920×1080 @125%、软件渲染/远程环境）UIA 触发顶栏主题按钮双向切换 + 屏幕逐帧抓帧目检
  （本次远程会话物理鼠标事件不生效，改走 UIA InvokePattern：与真实点击同一 Button Click 通道）：
  - 浅→深（收缩 converge:true）：旧浅色快照覆盖整窗 → 暖橙柔光圆环从四周向顶栏按钮圆心收拢、
    圆外先露深色，收尾按钮区为深色终态、无旧浅色圆盘残留；`[Theme] IsDark=ON` 落盘；
  - 深→浅（扩散 converge:false）：圆内先露新浅色、暖橙柔光边界向外推开旧深色，收尾浅色稳定、
    太阳↔月亮形变正常；`IsDark=OFF` 落盘；
  - 双向过程帧均无黑屏/空白帧、四角圆角正常，关闭主窗无覆盖层残留。

## V0.1.26（2026-12-30）Kaleidoscope 库升级 V2.11.17：主题按钮图标位恢复默认 14px（回到之前大小）

### Kaleidoscope 库升级（`ThirdParty/Kaleidoscope` 指针 `d4b4985 → eadc33a`）

- 库 V2.11.16 → V2.11.17：纠正 V2.11.15 把 `KxThemeSwitchButton` 图标位默认 14 → 20 的
  默认值方向——20px 是司南单个项目顶栏等大诉求，不应成为所有宿主默认；V2.11.17 把该按钮
  继承的 `IconSize` 默认值覆盖回 14px（`KxIconButton` 其它图标按钮仍默认 20px），宿主需要
  20px 时在实例上显式设 `IconSize="20"`；`SunMoonGlyph` 宽高改为绑定按钮 `IconSize`；
  `KxThemeRevealTransition` 按钮镜像尺寸兜底改读 `button.IconSize`（无效回落 14），正常路径
  仍读真实图标 ActualWidth/Height。库索引/文档/卡片同步，库版本 2.11.17。
- **AIris 侧主题按钮用库默认 14px（不设 `IconSize`）**：恢复 V0.1.24 及之前的大小。
  V0.1.25 升级 V2.11.16 时带入了 V2.11.15 的 20px 默认，顶栏主题钮比之前大一圈；本次随
  子模块升到 V2.11.17，AIris 不设 `IconSize`，图标位回到 14px（20px 仅司南顶栏显式配置）。
  `MainWindow.xaml` 顶栏主题钮注释同步口径；`00_ExeBuild` 重建后 `Kaleidoscope.UI.dll` 为 2.11.17。

### 验证

- MSBuild 0 error（仅既有 warning）；`00_ExeBuild\Kaleidoscope.UI.dll` 文件版本 `2.11.16.0 → 2.11.17.0`
  （产品版本 `2.11.17+eadc33a`），修复“运行目录仍是旧库默认 20px”的问题。
- `Tools/shot_ui.ps1 -pages monitor`：2560×1400 截图成功；顶栏主题钮深色太阳图标高亮像素 10×10、
  中心 (2412.5, 25.5) 在 52px 顶栏内居中，图标框回到 14px（V0.1.24 及之前大小），三窗钮与
  「Mock 数据」比例正常。

## V0.1.25（2026-12-30）Kaleidoscope 库升级 V2.11.16 + 深浅主题切换适配最新按钮形变与双向揭示过渡

### Kaleidoscope 库升级（`ThirdParty/Kaleidoscope` 指针 `8fa6e0b → d4b4985`）

- 库 V2.10.7 → V2.11.16（25 个提交）：`KxThemeSwitchButton` 换 `SunMoonGlyph` 单图形
  太阳↔月亮连续线描形变（三段链式、总 0.64s，V2.11.14 深→浅改光芒外扩缩短 + 太阳圆同步
  放大成满月，V2.11.15 图标位 14→20px 与同组手机 / 刷新图标按钮视觉等大）、新增
  `KxThemeRevealTransition` 双向圆形揭示过渡（560ms，切深收缩 / 切浅扩散、收缩方向旧图上方叠
  按钮实时投影层；V2.11.16 重写为原生分层覆盖窗 + 双快照位图合成，见下）、新增
  `KxSelectBox`/`KxSelectItem`、`KxRoundedClip.ContentClip`、库侧授权/完整性原生加固等；
  AIris 侧仅主题切换相关接入，其余控件变更不影响现有页面。

### 深浅主题切换适配（按钮形变 + 整窗揭示动效）

- `ThemeService.SetDark`：真实切换且主窗可见时先走库件
  `KxThemeRevealTransition.TryPlayForApplication(() => ApplyCore(dark), ResolveRevealAccent, converge: dark)`
  ——切深色（月亮→太阳）反向收缩、切浅色（太阳→月亮）正向扩散；揭示只负责 560ms 整窗换色，
  顶栏按钮随后继续把剩余光芒/月相形变做完；柔光带主色取新主题 `ThemePrimary`（C 方案品牌橙
  `#F97316`，两套主题同值），不再回落库默认紫；换字典 + 落 INI 抽为 `ApplyCore` 作回调。
  启动恢复（窗口未显示）/最小化时库返回 false，自动回落直接 `ApplyCore`（启动不播动画）；
  删除未使用的 `ThemeService.Toggle()`。
- `MainWindow.OnClosed`：调 `KxThemeRevealTransition.CancelCurrent()` 清理进行中的覆盖层。
- `MainWindow.xaml` / `MainViewModel.cs` 注释同步新口径：`IsDarkTheme` 双向绑定，控件点击
  瞬间翻转状态（两方向换肤点都在第 0 拍）→ VM setter → `ThemeService.SetDark`，禁止再绑 Command。

### 主题揭示过渡重写：原生分层覆盖窗 + 双快照位图合成（库 V2.11.16）

- **背景**：软件渲染 / 分层透明主窗下主题切换揭示卡顿（旧径向渐变实现 175~220ms/帧 ≈5fps；
  即使换 WPF 位图覆盖层，每次整窗呈递仍 ~28ms）；库 V2.11.16 按用户要求改彻底——整条揭示
  渲染链路重写、不保留旧径向渐变路径与兼容开关。
- **库实现（`ThirdParty/Kaleidoscope`，V2.11.16）**：
  - `KxThemeRevealTransition` 拆三文件：`KxThemeRevealTransition.cs`（公开 API/双快照捕获/按钮
    stage 几何）、`.Bitmap.cs`（`RevealSynthesis` 1024 档 LUT 环带并行合成 + 降级会话
    `WpfRevealSession`）、`.Native.cs`（主路径 `NativeRevealSession`）；
  - 主路径 = 独立 owned 原生分层覆盖窗（点击穿透/不抢焦点）+ `CreateDIBSection` 内存 +
    首帧整窗 / 后续 `UpdateLayeredWindowIndirect` 脏区提交；动画期间隐藏主窗内容根 `_host`
    停掉 WPF 软件呈递，按钮形变仍由 WPF 动画时钟推进 DP 并由覆盖窗逐帧镜像同步；
  - 收尾：`t ≥ 1` 整窗换新主题终态并恢复 `_host`，驻留 300ms（≥2 帧 Rendering）继续同步按钮
    0.64s 形变尾段后才销毁覆盖窗，修复结尾整窗空白闪帧；
  - 降级路径 `WpfRevealSession` 仅在原生覆盖窗创建/提交失败时启用；
  - 库索引工具同步修复：`kx_ui_audit.py` `collect_library_classes` partial 类去重（优先主文件）
    与声明头基类解析、`kx_ui_index.py` 生成物固定 LF 行尾；库版本 2.11.16，文档/卡片同步。
  - 与库 V2.11.15 合线：图标镜像尺寸兜底同步为 20px（与 `KxThemeSwitchButton.GlyphSize = 20`
    一致）；V2.11.15 已用于图标位 20px 改动，故揭示重写条目版本号顺延为 V2.11.16。
- **宿主侧**：`ThemeService.SetDark` 调用口径不变（`TryPlayForApplication(ApplyCore, ResolveRevealAccent,
  converge: dark)`）；`MainWindow` 内容根结构 / `OnClosed → CancelCurrent()` 保持兼容，无额外改动
  （主题按钮图标位 20px 与揭示镜像尺寸由库侧自动生效）。
- **实测（2560×1400 分层透明主窗，软件渲染，物理点击顶栏主题按钮双向 2 轮）**：
  - 动画阶段（t ≤ 570ms）帧间隔中位数 6.9~8.5ms、平均 7.7~9.5ms、p90 13.2~17.2ms；
    每帧合成 + 提交 avgWork 1.4~1.7ms、avgPres 0.9~1.2ms（对比旧实现 175~220ms/帧）；
  - 整场（含 300ms 收尾驻留）870~911ms、帧数 57~73；抓帧双向揭示圆边/柔光正常，过程帧与
    收尾帧均为正常新主题画面（无空白帧），按钮太阳/月亮镜像形变连续。

### 验证

- MSBuild 0 error；启动主窗正常、日志无异常（远程软件渲染环境软件渲染）。
- 物理点击顶栏主题按钮双向实机抓帧目检：深→浅正向扩散（暖橙柔光边界从按钮向外推开旧深色图）
  → 浅色稳定、按钮静态月牙；浅→深反向收缩（四周先露新深色、旧浅色向按钮圆心收拢、收缩方向
  按钮在旧浅色底片上完成月牙→太阳镜像形变）→ 深色稳定、按钮静态太阳；无覆盖层残留，
  `MainSetting.ini [Theme] IsDark` 往返落盘一致；重写后实测性能与收尾空白帧修复见上一节。
- `Kaleidoscope.UI` 索引 `--build`/`--check` 通过（类 67｜别名覆盖 67/67）。

## V0.1.24（2026-12-16）AutoDL 云 GPU POC 部署指南 + 顶栏导航液态玻璃滑动动效 + 主窗圆角分层抗锯齿

- **新增 `docs/AutoDL部署指南.md`**：把 §2.9.7「云 GPU 做 POC」落成可照抄操作版——
  选卡/镜像/计费策略（4090 24GB + 无卡模式省钱）、两个 pip 包（vllm≥0.11 + modelscope）、
  ModelScope 下 Qwen3-VL-8B-Instruct、vLLM 启动参数逐项解释（`--port 6006` 是 AutoDL 映射硬要求、
  `--enforce-eager` 规避 bbox 上移 14% 社区 bug、`--max-model-len 16384` 吃 5MP 帧视觉 token）、
  网络两条路（SSH 隧道推荐 / 自定义服务 https 域名及 413 限流坑）、引擎页字段对照、
  三层验收（合成图坐标 → AIris 链路 → 10 类零件批量检出率脚本）、12 条坑位表与费用参考。
- **`docs/AIris落地指南.md` §2.9.7**：加本文链接入口。

### 顶栏导航点击动效升级为液态玻璃滑动胶囊（2026-12-16 用户定版：样式不变）

- `MainWindow.xaml` 导航 ItemsPanel：`StackPanel` → 库件 `KxLiquidGlassBar`（V2.7.0）——
  选中白胶囊改由它绘制：切页时在 tab 间**弹簧滑动**（位置/宽度两路弹簧，宽度更软，
  切不同宽度项时像液滴被拖长再回弹）、按在选中项上放大 6% 抬升、松开回弹；
  导航条自身的玻璃底/亮边/外圈/柔影全部留空（库纪律「空刷子＝不画对应层」）——
  **导航区视觉与原版逐像素一致，只换动效**，不要手贱补 GlassFill/GlassStroke。
- `AiNavCapsule` 样式：删 `Margin`（项间距改由 `ItemSpacing=4` 控制，胶囊矩形与按钮
  矩形严格重合）；**选中白底从按钮模板移到滑动胶囊**（否则"瞬跳白底 + 滑动胶囊"
  双白块）；hover 垫改 `MultiTrigger`（只给未选中项，选中胶囊不再被叠亮）；
  其余（92% 白字/半高圆角/主色字/加粗）不变。附加属性 `KxLiquidGlassBar.IsActive`
  与 `IsChecked` 绑同一份 `IsCurrent`（前者驱动胶囊，后者管文字色）。
- `Tools/shot_ui.ps1`：UIA 导航定位条件放宽为 Button/RadioButton 双类型，
  更换导航控件实现后截图脚本不失效。
- 验证：MSBuild 0 error；5 页截图选中项橙色文字像素 275~357（对照态 69 即失效）；
  物理点击「审计追溯」实测：点击后 120ms 的中间帧胶囊位于旧位与目标之间（弹簧滑动
  生效）、900ms 后精确到位；浅深主题下导航颜色口径不变（全部字面值白系 + ThemePrimary）。

### Kaleidoscope 库升级 V2.10.7 + 主窗圆角改分层抗锯齿（消除四角像素毛刺）

- **submodule 更新**：`ThirdParty/Kaleidoscope` 指针 `d5dc2ac → 8fa6e0b`（库 V1.14.0 →
  V2.10.7，含 V2.10.6 KxShadowCard 圆角阴影浮层卡片 / KxNavButton 自定义内容配色修复 /
  KxLiquidGlassBar.PillCornerRadius，以及 V2.10.7 窗口圆角策略升级）。
- **主窗圆角毛刺根因**：非分层窗口圆角只能 `CreateRoundRectRgn + SetWindowRgn` 做 1bit
  硬裁剪（无抗锯齿），16px 圆角在深色桌面上可见像素阶梯；本机 Win10 19044 无 DWM 原生
  圆角 API，Win32 层没有第二条平滑路径。
- **修复（宿主）**：`MainWindow.UseLayeredWindow` 改**恒 true**——圆角与柔影交给 WPF
  合成器抗锯齿绘制，任何系统都平滑。旧注释"分层=5MP 画面单核 50%"来自 Image+BitmapSource
  旧帧路径，KxFrameSurface 推帧改造后已不成立：实测 Mock 相机 2592×1944@8fps + 整页软件
  合成，进程总 CPU ≈0.7%（单核等效 ≈10.5%），画面流畅。代价是 ClearType 降级为灰度
  抗锯齿（12px 中文仍清晰，Shots 目检确认），取舍=圆角视觉正确 > 文字亚像素锐度。
- **修复（库，V2.10.7）**：`ChromeBorderlessWindow` / `ChromeDialogWindow` 非分层分支补
  Win11 DWM 原生圆角轨道（`KxShellInterop.TrySetDwmRoundedCorners`，还原 ROUND / 最大化
  DONOTROUND），不再让 SetWindowRgn 覆盖系统抗锯齿边缘；Win10 保留 Region 回退，类头注释
  写明"Win10+非分层=圆角必毛刺，追平滑必须分层"的硬限制，杜绝后来者再走弯路。
- 验证：MSBuild 0 error；真实屏幕截还原态四角像素连续渐变无阶梯（浅/深主题各验，
  场景：启动最大化 → 还原 1920×1029 居中）；五页截图正常；顶栏物理点击「检测引擎」
  「审计追溯」实点生效；物理拖拽右边缘改宽 1920→1770 生效（分层下 WindowChrome
  缩放热区正常）；最大化态铺满工作区 2560×1400 不盖任务栏。

### 为什么

用户问「如何用 AutoDL 部署模型测试视觉识别效果、要装什么软件」——宿主侧
（`HttpDetectionEngine` + 四协议 + 引擎卡）已全就绪，唯一缺的是服务端部署的操作步骤；
本文补齐从租卡到检出率报告的全流程，软件清单明确为「云端 2 个 pip 包、本地 0 安装」。


## V0.1.23（2026-12-14）Kaleidoscope 库升级 V1.14.0 + 主题切换按钮换库件 KxThemeSwitchButton

- **submodule 更新**：`ThirdParty/Kaleidoscope` 指针 `359a43b → d5dc2ac`
  （库 V1.6.1 → V1.14.0，22 个提交：KxIconButton 圆形图标按钮族 + 24 网格图标库、
  KxThemeSwitchButton 主题开关、KxLiquidGlassBar、KxDateTimePicker、KxFrost 毛玻璃、
  KxScreenFit 弹窗适配、KxTitleBar、KxSettingsButton 等；WPF/WinForms 双栈同步）。
- **顶栏主题按钮换库沉淀件**：🌓 字符钮（AiTopGhostButton）→ 库
  `KxThemeSwitchButton`（V2.6.1）：26px 圆形图标钮 + 月亮↔太阳月相单向链动画
  （浅→深：月牙注墨→变圆→绽放成太阳；深→浅反向），图标任意 DPI 线条一致，
  自带 AccessibilityName「切换主题」。
  - `MainViewModel`：删 `ToggleThemeCommand`，新增 `IsDarkTheme` 双向属性——
    控件在动画拍子自己翻转状态，宿主绑 Command 会互相覆盖（控件头注释纪律①）；
    setter 调 `ThemeService.SetDark`（整字典替换 + INI 落盘不变）。
  - `MainWindow.xaml`：按钮区替换并更新头注释；顶栏彩底图标白字、hover 米白、
    柔光/描边/涟漪用白系半透明垫。
    【配色修复】五个颜色属性必须走 Style（`AiTopThemeButton`），不能写在实例上——
    KxIconButton 鼠标进入时把 Foreground 临时绑定到 HoverForeground、离开时
    ClearBinding，实例本地值会在第一次 hover 后被顶掉、回落到隐式样式暗灰键
    （Brush.Shell.FgDim），表现为"切深色再切回来按钮变暗回不来"；Style Setter
    在 ClearBinding 后仍生效，白色图标稳定恢复。
- **验证**：MSBuild 0 error；启动冒烟主窗正常；无障碍树确认按钮名「切换主题」；
  语义 Invoke + `click_ui.ps1` 物理实点（WindowChrome 命中验证）各点击两次，
  浅↔深往返切换成功、月相图标随主题翻转、页面主题字典联动正常。

## V0.1.22（2026-12-04）Kaleidoscope 库升级 V1.6.1 + UI 控件库按平台重构（WPF/WinForms 分目录）

### 一、submodule 更新

- `ThirdParty/Kaleidoscope` 指针 `7010d41 → 359a43b`（库 V1.6.1），submodule 内清理旧
  `Kaleidoscope.UI/bin|obj` 残留（旧工程目录已不存在，构建产物一并移除）。
- 库 V1.6.0 把 UI 控件库按平台重构：`Kaleidoscope.UI/` 成为跨平台 UI 总目录，下分
  `WPF/`（程序集仍 `Kaleidoscope.UI`）与 `WinForms/`（程序集仍 `Kaleidoscope.UI.WinForms`）；
  **程序集名/命名空间/类型名/`using`/目标框架裁剪属性全部不变，引用方只改 csproj 路径**。

### 二、AIris 侧同步

- `AIris.WPF/AIris.WPF.csproj`：`ProjectReference` 路径改为
  `..\ThirdParty\Kaleidoscope\Kaleidoscope.UI\WPF\Kaleidoscope.UI.csproj`。
- `App.xaml` 的 pack URI **无需改动**：实查新 DLL 资源表仍是 `themes/*.baml`
  （ChromeStyles/FreshStyles/ShellStyles/DefaultLight/Generic），资源路径未随物理目录漂移。
- `AGENTS.md` 约定索引同步：控件复用索引 README 改指 `Kaleidoscope.UI\WPF\README.md`、
  grep 路径改 `Kaleidoscope.UI/WPF/Themes/*.xaml`、KxFrameSurface/KxRenderPolicy 库件路径
  补 `WPF\`、新增 `WPF\AGENT_UI_GUIDE.md`（3 分钟视觉规范/尺寸速查/禁止清单）入口；
  submodule 行补充 UI 库按平台分目录说明。

### 三、验证

- MSBuild `AIris.WPF.csproj /t:Restore,Build`：**0 error**，`00_ExeBuild\AIris.WPF.exe` 生成。
- 启动冒烟：主窗「AI 智瞳」正常出现、Responding，库字典（顶栏胶囊/按钮/输入框/状态胶囊）
  加载无缺键；`Tools\shot_ui.ps1` 物理点击切 5 页截图目检（monitor/recipe/engine/audit/settings）
  全部正常。
- 弹窗链路：物理点击「新建配方」→ 弹窗正常打开（橙粉标题条/圆角/输入框/取消·下一步按钮
  样式齐全）→「取消」关闭正常。

## V0.1.21（2026-12-01）模型选型：VLX-Seek 观察项入档（region 检索式定位，等 3B 开源再 POC）

### 一、调研结论（2026-12-01）

- **VLX-Seek 1.5-10B**（om-ai-lab）进入选型观察项：**region 检索式定位**——不生成坐标，
  先把候选框编码成 region token（`<obj2><obj5>`）让 LLM 检索引用、再映射回框，
  与 LocateAnything 的坐标生成路线本质不同（框质量取决于 proposal 召回，召回不到即无解）。
  显式训练 absent-target rejection（`None` 输出）+ hard-negative 拒识样本，
  对防错场景「目标不存在必须如实报没有」语义最契合；**Apache 2.0 商用合规**（HF 模型卡标注）。
  官方 blog 直接对标：细粒度感知/具身 grounding benchmark 强于 LocateAnything，幻觉率更低。
- **暂不上卡的原因**：仅开源 10B（0.6B/3B 在路线图、未放权重），BF16 权重约 20GB、
  加视觉塔/proposal 检测器/KV **估算峰值 22GB+**，16GB 现场卡（5070 Ti）与 4GB 开发机都跑不动，
  需 24GB 卡（4090/5090）；无 vLLM/Ollama 集成（官方只有 Python 推理脚本，接 AIris 要自研
  FastAPI 走 `custom` 协议）；官方仅测 Linux CUDA/NPU 与 macOS MPS，**Windows 原生未验证**。
- **POC 接入思路存档**：`--bbox-list` 可直接喂 ROI 标画框、跳过内置 WeDetect 检测器——
  评估时按「同工位画面 + 同 prompt」做 A/B，对照框稳定性 / 拒识准确率 / 单帧延迟三项。
- 与 Qwen2.5-VL 的分工不变：通用理解/指令跟随与部署生态仍以 Qwen 系为准，VLX-Seek 只补
  「细粒度小目标 + 拒识」这项专用能力；用户手动选定的 Qwen2.5-VL-3B 链路验证配置不动。

### 二、文档改动

- `docs/AIris落地指南.md` §2.1：选型表新增 VLX-Seek-1.5-10B 行 + 结论段新增「观察项」说明；
- 同文 §2.9.2：引擎卡显存门槛表同步新增一行（估算 22GB+、需 24GB 卡，标注「官方未公布实测」）。

## V0.1.20（2026-11-28）Magpie 反代接入 + 启动卡顿治本 + 引擎页交互收口：DeepSeek V4.1 Flash 内置卡 + KxBackground 后台门面 + 牌堆悬浮重做

> **定位声明**：本条是**云端模型验证链路**，违反项目「全本地离线部署」定位——仅用于
> 开发机低配环境先跑通"真实模型 → 出框 → 判定 → 审计"全流程，卡上明确标注
> 「云端验证用 · 非离线部署」，现场交付仍以本地模型为准。

### 一、为什么走 Magpie 反代

- 本机 4GB 显存跑不动视觉模型：LocateAnything-3B 需约 11.7GB 显存 + Ampere 以上架构
  + Linux/WSL2 + 32GB 内存（落地指南 §2.9）；Qwen2.5-VL-3B（Ollama）43% 层卸载到 CPU，
  单帧 12~40s，且弱模型输出 label 恒为 `"name"`、框位置无效——全流程演示一帧都等不到。
- Magpie（`yetone/magpie`，本机 `magpie-windows-amd64.exe`，监听 `127.0.0.1:3425`）是
  **本地反代网关**：把 workbuddy / zcode / trae-cn 等多家云端模型统一成 OpenAI 兼容信封
  （`/v1/chat/completions` + `/v1/models`）。因此**不需要新增任何 HTTP 传输器**，
  直接复用 Kaleidoscope 的 `OpenAiTransport`（协议 `openai`）。
- 实测 DeepSeek V4.1 Flash：纯文本 2.2s、带图 grounding 2.2~4.0s（全尺寸 2304×1296 4.0s），
  token 约 1100/次，`bbox_2d` JSON 与中文 label 均正常。

### 二、模型目录发现沉库（同步沉淀 Kaleidoscope V2.4.7）

- **新增 `Kaleidoscope/Infer/InferModelCatalog.cs` + `InferClient.ListModelsAsync`**：
  OpenAI 兼容 `GET /v1/models`（vLLM / llama.cpp / LMDeploy / Magpie 通用）、
  Ollama `GET /api/tags`、Anthropic `/v1/models` 统一解析为 `InferModelInfo`
  （id / 展示名 / owner / 图像能力三态），视觉模型自动排前。
- **图像能力三态**（`ImageSupportKnown`）：Magpie 每项带 `modalities.input` 可确定；
  OpenAI 官方 / Ollama 不声明 → 标"能力未知"，UI 不误判成"纯文本"挡掉可用模型。
- **宿主删掉自建的 `AIris.Core\Detection\MagpieCatalog.cs`**（能力全部改走库入口，
  不留新旧两套解析——"换服务只换 `InferEndpoint`"）。
- **`BuildGroundingPrompt` 两处修正**（实测纯中文类目被忽略）：补中英同义词提示
  （杯子=cup / 手机=cell phone）+ 要求 label 用目标原名（弱模型会照抄示例 `"name"`，
  导致 `JudgeEngine` 按 label 匹配永远数不到件）。

### 三、界面（对照设计稿 C 方案）

- **引擎页推理参数卡**：「服务模型名」标签右侧新增「Magpie 模型」按钮（喜鹊图标 +
  文字）→ 拉取 `/v1/models` → 提示行（数量 / 图像能力统计）→ 胶囊列表（带 owner
  区分同名模型的不同提供方）→ 点选自动回填**协议 + 地址 + 模型名**。
- **添加引擎弹窗**：顶部新增 Magpie 快捷区（主题色卡片）——地址框 + 「⟳ 拉取模型」+
  模型下拉 + 提示行；选中模型自动填好整张表单（名称=展示名、许可证="云端验证用 ·
  非离线部署"、协议=OpenAI 兼容、地址=网关、模型名=完整 id）。
- **喜鹊图标**：官方 SVG（`magpie-small.svg`，44×44 单 path）转 WPF `Geometry`
  内联到 `AIris.WPF\Assets\MagpieLogo.cs`，`Fill={DynamicResource ThemeTextFg}`
  随明暗主题自动换色，无需两套 PNG。
- **拉取改 async void**（`ConfigureAwait(true)` 回 UI 线程）：本机 38ms，远程网关可能
  到 3s，同步 `GetResult()` 会冻结整个界面（违反"UI 线程禁做网络 IO"红线）；异常全部
  就地转提示文本，防 async void 崩进程；拉取中按钮禁用防连点。

### 四、内置引擎卡

- `EngineRegistry.Builtin` 新增 `deepseek-flash-magpie`：名称「DeepSeek V4.1 Flash
  (Magpie)」、协议 `openai`、地址 `http://127.0.0.1:3425`、模型
  `workbuddy/deepseek-v4.1-flash`、超时 30000ms、许可证胶囊「云端验证用 · 非离线部署」。

### 五、验证

- 库探针：`ListModelsAsync` → Magpie 38ms 返回 12 个模型（11 个确认支持图像 +
  1 个纯文本沉底），owner 与图像标记全对；
- 引擎页实点：点「Magpie 模型」→ 12 个胶囊 3 行 → 点「DeepSeek-V4.1-Flash · workbuddy」
  → 协议切 OpenAI 兼容、地址切 3425、模型名填 `workbuddy/deepseek-v4.1-flash`；
- 添加引擎弹窗实点（明/暗两套主题）：「⟳ 拉取模型」→ 下拉自动选第一个视觉模型 →
  名称/许可证/协议/地址/模型名一次填好，喜鹊图标随主题换色正常。

### 六、引擎页交互收口与牌堆悬浮重做

- **切换引擎去掉确认弹窗**（用户定版）：展开态点非当前牌 = 直接切换并自动收拢；
  删除 `IAppHost.ShowEngineSwitch` 接口与实现、`EngineCardVm.SwitchCommand` 死代码，
  `EngineViewModel.SwitchTo` 由异步确认改 void 直切；点当前牌 / 点空白 = 收拢。
- **Tooltip 范围修正**：只删除引擎卡片上的 2 处（服务参数行、删除按钮），
  AddEngineDialog 9 处与 EnginePage 表单/页头 7 处全部恢复，其余 6 个文件回滚——
  上一轮全仓正则误删 48 处/8 文件，教训记入操作纪律。
- **Magpie 反代卡标注上游平台**：`EngineCardDefinition` 新增 `Gateway`（反代平台标记）+
  `VendorName`/`DisplayName`（`Name (平台)`），Clone 同步复制；内置 Magpie 卡
  `Gateway="magpie"`；`AddEngineDialog` 从 Magpie 快捷区点选后保存也标记 `Gateway`；
  卡片标题拆成「模型名（13px 粗）+ 平台括号（11px 灰）」，长平台名不再挤掉主名；
  许可证行右侧加喜鹊矢量标 + `Magpie` 小字（仅 `IsMagpie` 卡显示，主题色跟随）。
- **牌堆悬浮重做（"看着怪"三根因全修）**：
  ① 投影不再挂牌面——`DropShadowEffect` 会把整卡（含文字）先渲染成位图、
     ClearType 失效，悬停时文字明显发虚；改为模板内独立影子层（纯色圆角 Border，
     索引 0）淡入 + 懒挂 `BlurEffect(16)`，牌面文字始终 1:1 清晰；
  ② 命中区与视觉层分离——外层透明 Grid 固定不动，只让牌面上浮，杜绝
     "上浮→下边缘脱离鼠标→MouseLeave→回弹"的无限抖动；
  ③ 收拢态只微浮 2px（一叠纸，浮太多和纸边脱节），展开态浮 6px（"拿起一张"）；
  影子浓淡走主题键 `ThemeCardShadow`（浅色 `#33000000` / 暗色 `#99000000`，
  暗色底上淡黑完全看不见）；`Relayout` 前 `ClearHover()` 清残留，
  避免切换后某张牌带着 -6px 位移和影子被收拢、下次展开"凭空浮着"。
- **验证**：构建 0 error；浅色/暗色两套截图目检——收拢态微浮 + 淡影、展开态
  上浮 6px + 柔和影子、文字边缘锐利无发虚；实际模型保持用户所选的 Qwen2.5-VL-3B 不动。

## V0.1.19（2026-11-28）监控画面链路整改与模型接入：KxFrameSurface 库件接入 + 渲染策略库化 + 限流离散化修正（9fps→20fps、呈现层零额外延时）

### 一、问题：真机 RTSP 5MP@8fps 单核 63.4%，视频明显卡顿

- **现象**：真机相机 2592×1944@8fps 运行时单核 CPU 实测 63.4%（5 秒窗口采样），
  画面周期性卡顿，切页/拖动窗口响应迟滞。
- **根因四处（按开销排序）**：
  1. `Services/Imaging.ToBitmapSource` 每帧对 5MP 帧做 GDI+ 24bpp→32bpp 整帧格式转换
     （LockBits 固定请求 32bppArgb 读 24bpp 相机裸流，GDI+ 内部转换实测 20~40ms/帧），
     再 `new byte[20MB]` + `BitmapSource.Create` 整块再拷一次 + Freeze——每帧约 40MB
     内存流量 + 20MB 大对象堆分配，GC 与 LOH 碎片造成周期性卡顿；
  2. `MonitorViewModel.OnFrame` 每帧无条件 `Dispatcher.BeginInvoke` 一个闭包，UI 渲染
     慢于采集时任务在队列里无限积压——画面延迟越拖越大（"越跑越卡"）；
  3. 启动链无条件 `RenderOptions.ProcessRenderMode = SoftwareOnly`，叠加主窗
     `AllowsTransparency=True`（分层窗本身强制整窗软件渲染）：5MP 帧 8fps 的
     缩放/合成全压 CPU；
  4. `MonitorPage.RedrawBoxes` 每帧全量重建检测框元素并 `new SolidColorBrush`
     （Clear + 逐项 Add 各触发一遍 CollectionChanged → 同一帧重绘两遍）。
- **对照实测（整改后）**：监控台 45.3% vs 切到配方中心（画面推送停、相机仍取流）
  41.1%——显示渲染只占约 4 个百分点；**剩余大头是 RTSP 5MP H.264 软解码单线程
  35.9%**（线程级采样确认），属相机流固有成本。解码线程 `BufferSize=1` 无积压，
  8fps 解码约 45ms/帧仍在 125ms 预算内，不会掉帧。

### 二、方案：库件 `KxFrameSurface` 收口高频帧呈现（同步沉淀 Kaleidoscope.UI V2.4.6）

- **新增 `Kaleidoscope.UI/Views/KxFrameSurface.cs`**（库件，两宿主共用）：
  - **复用同一个 WriteableBitmap**：分辨率/格式不变时零重建、零新对象，每帧只
    `WritePixels` 原地更新；
  - **源格式直拷**：`PushFrame(IntPtr scan0, w, h, stride, KxFramePixelFormat)` 按源
    像素格式（Bgr24/Bgra32/Pbgra32）整块内存拷贝，**零格式转换**（5MP 24bpp 实测 1~3ms）；
  - **丢帧背压**：UI 来不及渲染时新帧直接覆盖旧帧，Dispatcher 队列永不堆积
    （`DroppedFrames` 诊断计数）；
  - **合并调度**：多次推帧合并为一次 `DispatcherPriority.Render` 渲染，输入/绑定优先；
  - **`SurfaceChanged` 事件**：首帧/换分辨率/换格式时触发一次，宿主挂一次位图即可；
  - 可选 `MaxFps` 限流、`Clear()` 回空态、`Dispose()` 幂等。
- **宿主接入**：
  - `MonitorViewModel`：删除 `Imaging.ToBitmapSource` 调用，改按 `bmp.PixelFormat` 映射
    格式后 `LockBits` 取 `Scan0` 直推（白名单外格式才回落 24bpp 转换兜底）；
    `FrameImage` 只在 `SurfaceChanged` 时赋值；检测结果按**引用比较**去重（RunMonitor
    仅在检测更新时换新 List），框/信息行都没变就完全不进 Dispatcher；
  - `RecipeEditorViewModel`：同一套口径接入（编辑页 ROI 预览共用 `RunMonitor.FrameReady`），
    非预览态立即返回（旧实现订阅不退订且无条件转大图，后台每帧白转一张 5MP）；
  - `MonitorPage.RedrawBoxes`：CollectionChanged 合并为一次 `DispatcherPriority.Render`
    重绘（Clear + Add 只建一遍 UI 元素）。
- **删除 `Services/Imaging.cs`**（唯一调用点已迁走，不留新旧兼容分支）。

### 三、渲染策略库化：`KxRenderPolicy` + 分层窗联动（默认走 GPU）

- **新增 `Kaleidoscope.UI/Rendering/KxRenderPolicy.cs`**（沉淀 YoloDetector v2.10.3
  远程双指针现场结论）：
  - 默认**硬件渲染**（`RenderMode.Default`，驱动异常自动回落，不强制 Hardware）；
  - 仅检测到已知远程控制/串流软件（UU 远程 GameViewer/向日葵/ToDesk/RustDesk/
    TeamViewer/AnyDesk/贝锐）才切软件渲染（避免远程画面双指针）；
  - INI `[App] ForceSoftwareRendering` 三态覆盖：留空=自动 / 1=强制软件 / 0=强制硬件。
- **主窗分层窗联动**：`MainWindow.UseLayeredWindow => !KxRenderPolicy.IsSoftwareRendering`
  ——硬件渲染环境关分层（`AllowsTransparency=True` 会强制整窗软件渲染，视频无法走 GPU；
  关掉后圆角走基类 SetWindowRgn 物理裁剪，主窗默认最大化视觉零差异，文字恢复 ClearType）；
  软件渲染环境保持分层（反正都是 CPU，保留真圆角与柔影）。

### 四、KxImageStage 视频场景增强（库件，同步沉淀）

- **`GridVisibleWhenFrame` DP**（默认 true 保旧观感）：有帧时是否仍绘制网格底纹。
  真机帧不透明，网格被完全遮挡却仍逐帧重绘（~500 tile/帧固定开销）；监控台绑
  `IsMockMode`（Mock 透明帧要网格当台面底纹，真机收起），编辑页显式 False。
- **`FrameScalingMode` DP**（默认 `LowQuality` 双线性）：WPF 对缩小默认 Fant 高质量
  重采样，5MP→1MP 软件渲染下单帧 10ms+；视频预览用双线性视觉差异几乎不可见。

### 五、延时归因（2026-11-28 追加）：φ 相位法证伪，真凶是限流离散化

- **背景**：用户反馈「画面延时比较严重」。先用「相机 OSD 秒跳变相位 φ」做间接测量，
  得到 AIris 显示路径 φ≈789ms、ffmpeg 直连 φ≈214ms，据此怀疑 OpenCV 缓冲积压。
- **φ 相位法被证伪**（两处硬伤）：
  1. 秒跳变检测靠「灰度差超阈值采样点占比」，而 OSD 每秒只变 2 位数字，差分量常低于阈值
     → 漏检；漏检使相位采样点错乱，可算出任意假值（同路径两次测 171ms vs 308ms 即为噪声）；
  2. φ 是 mod 1s 的相位，**整数秒的积压完全测不出**——这是该方法的结构性缺陷。
- **决定性实验（cvprobe 探针，两轮）**：
  - **pair 对比**：独立线程按相机速率持续 `Read`（复刻 AIris 实际读法），主线程每 500ms
    取最新帧快照 + 同步 BitBlt 截 AIris 屏幕，把两侧 OSD 裁出拼图比对。
    结果 **14 对中 13 对秒数完全相同**（唯一差异是采样恰好跨秒边界）→
    **AIris 显示层相对 OpenCV 直连读帧的额外延时 ≈ 0**。
  - **readstat**：持续读 10 秒得 208 帧 / 20.7fps，`Read` 返回间隔平均 **48.2ms**、
    中位 49.8ms（相机帧间隔 50ms），**立即返回（<5ms）占比 0.0%** →
    解码链路完全实时、无任何积压。
  - 反向验证：探针初版每 500ms 才 `Read` 一次，读到的 OSD 卡死在同秒不动——
    证明「读频低于产速必然积压」，而 AIris 是死循环持续读，不满足该条件。
- **真凶：`RtspCameraSource.MaxFps = 12` 的限流离散化**：
  限流判据是「距上次接受 ≥ 1000/12 = 83.3ms 才收」，而相机帧间隔固定 50ms
  → 50ms 被拒、100ms 才收 → **实际只有 10fps**（信息行实测 9fps），且节拍是
  100ms 一停一顿。快速运动下每秒仅 9~10 张，观感就是"慢半拍"；
  而 YoloDetector 未限流跑满 20fps，**两项目的流畅度差异正源于此**。
- **修复**：
  1. `ServiceHub` 建相机时 `MaxFps = 0`（不限流，跑满相机 20fps）——每帧成本已被
     下采样压到约 5ms，20fps 合计约 10% 单核，完全可承受；
  2. **解码后立即下采样**（新增库件 `RtspFrameCapturer.MaxPixelWidth`，AIris 设 1600）：
     旧链路把 2304×1296 全尺寸图一路搬到 UI，每帧多三次大图操作（Clone 9MB +
     Mat→Bitmap 9MB + 呈现面缩放）；现在解码输出处一次 `INTER_AREA` resize（2~3ms），
     后续 Clone/转换/推帧全部只处理 1600×900，信息行分辨率同步报告下采样后尺寸。
- **实测收益**：显示帧率 **9fps → 20fps**（跑满相机）；单核 CPU 170.3% → 185.9%
  （+15.6pt，其中解码 20fps 是主要固定成本）；延时保持与直连读帧同步（pair 实验零偏差）。

### 六、验证

- **构建**：`MSBuild AIris.WPF.csproj` 0 error（Kaleidoscope.UI / AIris.Core 级联通过）。
- **真机实测**：RTSP 2592×1944@8fps 画面正常，检测框/工步推进/NG 告警/审计落档全链路正常；
  截图目检（浅色 C 方案观感不变）。
- **延时/帧率实测（2026-11-28 追加）**：`cvprobe readstat` 确认 Read 间隔 48.2ms、立即返回 0.0%；
  `pair` 对比图 14 对 OSD 秒数零偏差；信息行 `1600 × 900 · 20 fps`。
- **CPU**：63.4% → 45.3%（监控台检测运行中，单核口径）；渲染策略日志确认当前环境
  命中 UU 远程 GameViewerService 自动切软件渲染（远程场景预期行为，本地 GPU 环境更低）。
  放开限流后 20fps 口径为 185.9%（相机 2304×1296@20fps HEVC 软解是主要成本）。
- **YoloDetector 同步**：预览链路改用同一库件（见其 CHANGELOG v2.11.4）；
  `RtspFrameCapturer.MaxPixelWidth` 默认 0（不下采样），对需要全尺寸的宿主零影响。

## V0.1.18（2026-11-28）Mock 收口为全局开关 + 顶栏状态胶囊真实化

### 一、Mock 收口：两处独立 Mock 选项 → 顶栏「Mock 数据」一键全局切换

- **问题**：Mock 原先分散在「引擎页 Mock 引擎卡」和「设备页相机类型 = Mock 合成画面」两处，
  且可各自独立选中，导致"引擎是 Mock、相机是 RTSP"这类混合态难以解释；用户要求收拢为一处。
- **新增全局 Mock 数据模式**（`[App] MockMode`）：ON = 相机与检测引擎**同时**使用内置演示数据，
  顶栏状态胶囊旁新增「Mock 数据」按钮作为唯一开关（激活时按钮高亮 + 文案带「· 开」）。
  - 切换走 `ServiceHub.SetMockMode(bool)`：持久化 INI → 相机/引擎热切换（不重启）→
    广播 `MockModeChanged` 通知各页刷新；关闭时按 INI 保存的真实相机 + 真实引擎卡恢复。
  - 二次确认框写明影响范围与"真实配置会保留、关闭后自动恢复"。
- **引擎页删除 Mock 卡**：`EngineRegistry.Builtin` 只剩 4 张真实模型卡
  （LocateAnything-3B / Qwen2.5-VL-7B / Qwen3-VL-8B / Qwen2.5-VL-3B）；
  `Create("mock")` 仅为旧 INI 兼容保留（返回 Mock 引擎，不生成卡片）。
  新增橙色提示条：MockMode 期间明示"真实卡暂不生效"；点任意卡「切换到此引擎」自动退出 Mock。
- **设备页删除 Mock 相机选项**：相机类型下拉只剩 RTSP / 海康 GigE 两档；
  `CameraKind` 归一化（旧 `mock`/未知值 → `rtsp`），Mock 语义完全由 `[App] MockMode` 承载。
  MockMode 期间相机参数照常保存，但保持合成画面，关闭 Mock 后生效（提示条明示）。
- **监控台演示控制条按 MockMode 显隐**：真机 + 真实引擎时驱动 MockScene 没有意义，
  会误导成"点一下真机画面会变"；非 Mock 模式隐藏整条，并保留既有"真实引擎失败自动回落 Mock"兜底。
- **旧配置首次迁移**（只发生一次）：`CameraKind=mock` 或 `ActiveEngineId=mock` 视为原本在演示态
  → 自动写 `MockMode=ON`；`ActiveEngineId=mock` 迁移到商用主力卡 `qwen3-vl-http`。

### 二、顶栏状态胶囊真实化（修复"永远绿色在线"）

- **根因**：`MainWindow.xaml` 相机胶囊文本 `Text="相机在线"` 与两个圆点 `Fill="#FFB6F0CE"`
  全部写死；引擎胶囊文本虽绑 `EngineIndicator` 会变，圆点颜色却始终绿色。
- **修复**：文本与圆点颜色都绑运行态——
  - 引擎：`EngineIndicator` + `EngineStatus`（ok=在线绿 / warn=回落 Mock 或 Mock 演示橙 / off=未接入红）；
  - 相机：`CameraIndicator` + `CameraStatus`（ok=在线绿 / warn=Mock 橙 / off=离线红）。
  - 新增 `DispatcherTimer`（1s）轮询 `Monitor.Camera.IsConnected` + `Monitor.Engine.IsLoaded`：
    相机断流/重连、引擎探活/切换都能在 1s 内反映，不依赖单一 StateChanged 事件。
- 颜色用顶栏专用字面值（顶栏是固定橙粉渐变彩底，浅深主题下一致）；页面内控件仍一律走 `Theme*` 键。

### 三、实测验证（物理实点 + 截图目检）

- 启动（MockMode=ON）：顶栏「引擎 Mock」「相机 Mock」双橙 + 按钮高亮；演示控制条可见；
  「一键摆齐」→ 工步 1-4 连续 OK、工步 5 判定中，日志与截图存档正常。
- 点「Mock 数据」→ 确认「关闭」：顶栏变「引擎 回落 Mock」橙 +「相机 在线」绿
  （RTSP 192.168.1.188:554 真机画面 2592×1944 实时显示），演示控制条隐藏。
- 引擎页点 Qwen2.5-VL-3B「切换到此引擎」：确认框含 Mock 提示 → 确认后自动退出 Mock，
  引擎变绿「引擎 在线」，卡片高亮 + 参数回填（Ollama / 11434 / qwen2.5vl:3b），相机红「离线」（重连中）。
- 重启程序：MockMode=ON 持久化生效，直接回到演示态。测试后 INI 已恢复
  （MockMode=ON + ActiveEngineId=qwen3-vl-http）。

## V0.1.17（2026-11-28）内置 Qwen2.5-VL-3B（Ollama 本地）引擎卡 + 修复真实模型两处链路 bug

### 一、新增内置引擎卡：Qwen2.5-VL-3B（Ollama 本地先验）

- `EngineRegistry.Builtin` 增加第五张卡：`qwen25vl-3b-ollama`，显示名「Qwen2.5-VL-3B」，
  协议 `ollama`（原生 `/api/chat`）、地址 `http://127.0.0.1:11434`、模型名 `qwen2.5vl:3b`、
  超时 **120000ms**（冷启动含模型加载约 27s，默认 5000ms 必超时）。
- 用途：4GB 显存开发机/办公机的**链路先验**（落地指南 §2.9.5），不是产线精度方案；
  卡片许可证胶囊按 Apache 2.0 绿标。
- 引擎页卡列 5 张（4 列等分，第 5 张换行），页头 ASCII 布局图与 VM 注释同步。

### 二、修复真实模型两处「接不通 / 判不出」的链路 bug（2026-11-28 实测）

- **`InferTransportBase`：HttpClient.Timeout 二次修改异常**——.NET Framework 的 HttpClient
  在发出过第一个请求后再设置 `Timeout` 会抛 `InvalidOperationException`（"此实例已经启动了
  一个或多个请求。只能在发送第一个请求之前修改属性"）。旧实现每次请求都改 Timeout，
  而引擎页调用顺序恰好是「先 ProbeAsync（GET /api/tags）→ 再 DetectAsync（POST /api/chat）」，
  **第二个请求必炸**，表现为"探活在线、检测永远降级 Mock"。改为
  `HttpClient.Timeout = InfiniteTimeSpan` + 每请求 `CancellationTokenSource.CancelAfter(ep.TimeoutMs)`
  （探活仍从紧 ≤3s）。
- **`BoxParser`：JSON `bbox_2d` 丢 `label`**——旧实现 `BuildBox(..., "")` 把所有真实模型框的
  Label 置空，而 `JudgeEngine.CountMatched` 明确跳过空 Label 框（无法确认框属于哪个零件），
  结果是**真实模型即使出框正确也永远判成"缺件 NG"**。改为在 `bbox_2d` 所在 JSON 对象片段内
  取 `label`（`label` 写在 `bbox_2d` 前后都兼容，只扫当前对象不串相邻框）。

### 三、实测验证（本机 Ollama `qwen2.5vl:3b`，GTX 1650 Ti 4GB / 16GB）

- `InferClient` 临时探针：`/api/tags` 探活 35ms → `/api/chat` 800×600 合成图检测 22.1s，
  解析出 `blue rectangle (257,194)-(520,394)`，`LABEL_PARSED=True`。
- 引擎页实点：新卡「切换到此引擎」→ 页头「Qwen2.5-VL-3B · 已就绪」+ 主色描边 + 当前引擎胶囊；
  协议/地址/模型名/超时正确回填；「测试连接」绿色胶囊「探活在线 · 4ms」。
- 监控台实点：真实引擎出框后信息行显示 `Qwen2.5-VL-3B 39276ms`，**不再回落 Mock**；
  2592×1944 RTSP 真机帧单帧约 39s（3B 性能现实，产线仍按 §2.9.6/§2.9.7 选型）。
- 测试后 `ActiveEngineId` 已还原为 `mock`（运行数据不改，卡参数与卡片保留）。

### 四、文档同步

- `docs/AIris落地指南.md`：§2.4/§2.8 内置卡数 4→5；§2.9.1 追加 2026-11-28 实测行；
  §2.9.2 增加 Qwen2.5-VL-3B（GGUF 3.2GB，4GB 唯一可跑）门槛行；§2.9.5 重写为
  `qwen2.5vl:3b` 实测（拉取/内置卡/手填参数/耗时/能验不能验）。
- `README.md`：引擎可插拔条目补 Qwen2.5-VL-3B（Ollama 本地先验）。

## V0.1.16（2026-11-28）RTSP 网络相机接入：复用 Kaleidoscope 拉流 + 相机配置界面改造 + 保存即热切换

### 一、相机接入：新增 RTSP 网络相机源（复用库，不另造轮子）

- **新增 `AIris.Core/Camera/RtspCameraSource.cs`**（实现 `ICameraSource`）：薄适配层，
  内部直接复用 Kaleidoscope.Detection 的 `RtspFrameCapturer`（OpenCV VideoCapture 拉流 +
  连续失败重连 + 看门狗强杀重建），本类只做两件库不做的事——① Mat（BGR8）→ 统一
  `Bitmap` 帧格式（逐行按 Stride 拷贝，兼容 OpenCV 行对齐填充）；② 实现 AIris 相机接口。
- **AIris.Core.csproj** 补 `Kaleidoscope.Detection` ProjectReference + OpenCvSharp HintPath
  引用（库内为 vendor DLL 引用，不随 ProjectReference 传递编译引用）；native 依赖
  （OpenCvSharpExtern / opencv_videoio_ffmpeg4100_64）经 ProjectReference 自动流转到
  `00_ExeBuild\`，与 YoloDetector 同款接入方式。
- 断流自愈完全委托库实现（本类不重复造轮子）：网络闪断/相机重启时自动重建流，画面恢复。

### 二、设备配置扩展（`DeviceConfig` / INI `[Camera]`）

- 新增 `CameraKind`（`mock` / `rtsp` / `hik`，默认 mock）——决定 ServiceHub 装配哪个相机源。
- `CameraPort` 默认值 **8080 → 554**（RTSP 标准端口；相机端本身没有"端口设置"，
  端口是协议默认值，原 8080 属于不合理默认值）。
- 新增 `RtspChannel`（安格华 `stream{channel}`，0 起）与 `RtspUrlFormat`
  （默认 `rtsp://{ip}:{port}/stream{channel}`，占位符 `{ip}/{port}/{channel}`，
  换品牌只改模板不改代码）。
- `AppSettings.ReadDevices/WriteDevices` 同步读写上述四个字段（旧 INI 缺字段自动回落默认值）。

### 三、设置页相机参数改造（`SettingsPage.xaml` / `SettingsViewModel.cs`）

- 新增「相机类型」下拉（Mock 合成画面 / RTSP 网络相机 / 海康 GigE 相机）。
- 字段重排：相机 IP + RTSP 端口 + RTSP 通道 + 曝光（仅 GigE 有效）+ RTSP 地址模板整行。
- **采集测试帧改为真实探测**：RTSP 模式后台 TCP 探测相机端口（3s 超时，不阻塞 UI 线程），
  成功回显实际 RTSP 地址；失败给出排查清单（ping / 端口 554 / 同网段）。
- 左导航相机状态点按真实连接态显示（不再硬编码 Online）：Mock 在线 / RTSP 已连接 /
  未配置 / GigE 桩未接入。

### 四、相机热切换（保存即生效，不用重启）

- `RunMonitor`：`_cam` 改为可换实例 + `_camSync` 串行化；新增 `SwapCamera(next)`
  （退订旧相机事件 → 停旧 → 换实例 → 订新 → 按运行态决定是否启动；相机日志改用
  方法订阅 `OnCamLog`，lambda 订阅退不掉会导致热切换串线）+ `Camera` 属性。
- `ServiceHub`：新增 `CreateCamera()`（按配置装配 mock/rtsp/hik，读配置失败回落 Mock）
  与 `ApplyCamera()`（重建 + SwapCamera）；设备页保存后立即调用。
- 实测验证：Mock ↔ RTSP 双向切换画面即时变化，无需重启；重启程序后按 INI 配置
  自动重连 RTSP 相机（握手约 5.7s，含首帧）。

### 五、真机实测记录（2026-11-28，安格华网络相机）

- 相机 `192.168.1.188`，`rtsp://192.168.1.188:554/stream0`，本机以太网 `192.168.1.254` 同网段。
- 监控台出画 **2592 × 1944 @ 8 fps**，画面带相机 OSD 水印/时间戳，运行 10 分钟无断流报错、
  内存 485MB / 46 线程稳定。
- 「采集测试帧」TCP 探测回显 `TCP 端口可达：192.168.1.188:554` + 实际 RTSP 地址。

## V0.1.15（2026-11-23）落地指南补「开发机与部署硬件门槛」实测速查

### 一、新增 §2.9 开发机与部署硬件门槛（`docs/AIris落地指南.md`）

- **§2.9.1 开发机实测样本**：2026-11-23 实测 LENOVO 82B6（R7 4800H / GTX 1650 Ti **4GB** /
  16GB 内存 / Win10 22H2），含驱动 **ProblemCode=43** 的完整状态记录；表头留「换机追加一行」，
  附驱动/显存自查命令（`nvidia-smi` + `Get-PnpDevice`）；
- **§2.9.2 三张引擎卡显存门槛**：LocateAnything-3B（la_flash 峰值 11.7GB）/ Qwen2.5-VL-7B
  （BF16 ≈14GB）/ Qwen3-VL-8B（BF16 16~17GB、FP8 ≈9GB）逐卡对 4GB 显存判死；补**架构代际红线表**
  ——原生 BF16 需 Ampere（≥8.0）、原生 FP8 需 Ada（≥8.9），Turing 只有 FP16 / INT4 可用档；
- **§2.9.3 部署形态选型**：vLLM / llama.cpp server / Ollama / 自研 FastAPI 按 Windows 原生、
  量化、吞吐、显存效率、接入协议五维对照 + 单工位/多工位决策树；明确 AIris 单相机场景
  llama.cpp 即可，vLLM 是「多工位形态」落地后的刚需；
- **§2.9.4 vLLM on Windows**：官方不支持原生 Windows，三条可行路径逐条列硬性要求——
  WSL2（算力 ≥7.5）/ Docker Model Runner（**算力 ≥8.0**）/ 社区 fork（**显存 ≥12GB**）；
- **§2.9.5 本机 Ollama 链路验证**：可照抄步骤（`ollama pull qwen3-vl:4b` → `/api/tags` 探活 →
  引擎页配 `openai` 协议 + `http://127.0.0.1:11434/v1` + **超时 60000**），并划清
  「能验链路 / 不能验性能精度」的边界；
- **§2.9.6 硬件采购门槛**：POC 最低 12GB（3060 12G）、Qwen3-VL-8B 最低 16GB **Ada**、
  Qwen2.5-VL-7B 原精度 16GB、多工位 24GB；内存同步 32GB 起；
- **§2.9.7 云 GPU 做 POC**：租 4090 24GB + Linux + FP8 权重的落地路径，重申出货必须本地服务。

### 二、§2.7 已知坑补两条

- **vLLM 上 Qwen3-VL 框坐标整体偏移**：默认编译模式下 bbox 系统性上移约 **14% 图像高度**
  （社区 issue #29595；0.20~0.23 仍在、0.17 正常、8B 已确认受影响）；对 ROI-IoU 判定致命，
  上线前必须用「已知框位置的合成图」验收坐标；对策 `--enforce-eager` 或
  `--compilation-config '{"mode":0,"cudagraph_mode":"FULL"}'`（保留 CUDA graph，解码约快 4.5%）；
- **小显存/小模型默认超时太短**：引擎卡默认 5000ms，4GB 卡或 CPU 卸载时单帧秒级 → 每帧超时降级；
  低配试跑前改 60000，16GB 生产机维持 5000。

### 三、交叉引用与元信息

- §2.5 接入步骤补「开发机先验链路」指引（指向 §2.9.5）；
- 第五节「事实来源」表补 §2.9 一行；文件头「最后核对」版本号同步 V0.1.15；
- `AGENTS.md` 约定索引补一条「判断某台机器能不能跑某张引擎卡 / Windows 部署形态选型 → 落地指南 §2.9」。

## V0.1.14（2026-11-23）检测引擎卡扩展：Qwen3-VL-8B + 自定义引擎（添加/删除/独立参数）

### 一、引擎卡独立连接参数（Core 层）

- 新增 `AIris.Core\Model\EngineCardDefinition`：引擎卡定义（Id/Name/LicenseNote/IsMock/IsBuiltin +
  该卡独立的 Protocol/HttpBaseUrl/HttpModel/ApiKey/HttpTimeoutMs）；内置卡只由 `EngineRegistry` 预设，
  自定义卡由「＋ 添加引擎」创建；
- 新增 `AIris.Core\Store\EngineCardStore`：落 `Data\EngineCards.json`（`Overrides` 内置卡参数覆盖 +
  `Custom` 自定义卡两段；现场数据不入库）。文件损坏按空处理不拖垮启动；读写带 lock；
- `EngineRegistry` 重写：`Builtin` 内置 4 卡（Mock / LocateAnything-3B / Qwen2.5-VL-7B / **Qwen3-VL-8B**，
  带默认连接参数与许可证说明）→ `AllCards()` 合并 store 覆盖与自定义卡 → `Find()` / `Create()` /
  `DefaultProtocol()` 全部支持卡 id（含 `custom-xxxxxxxx`）；
- `AppPaths.EngineCardsFile` 新增数据文件路径；`ServiceHub` 装配 `EngineCardStore` 并做
  **旧 INI 首次迁移**（单套全局 HTTP 参数 → 当前引擎卡，只发生一次，老现场升级无感）。

### 二、引擎页（设计稿 data-page="engine" 对位实现）

- 引擎卡从 3 列改 **4 列**：新增 **Qwen3-VL-8B**（Apache 2.0 · 商用主力，当前默认 HTTP 引擎卡），
  Qwen2.5-VL-7B 标注「上一代对照」（保留给不接受量化的现场）；
- 每张卡新增**服务参数小字**（协议 · 模型名）——切卡前一眼看清连的是哪套服务；
- 页头新增 **「＋ 添加引擎」**（`btn sec` 同款，与配方中心「＋ 新建配方」一致），
  弹窗 `AddEngineDialog`（`ChromeDialogWindow` + `AiInput`/`AiBtn*`）：引擎名称 / 许可证说明 /
  推理协议 / 服务地址 / 模型名 / API Key，校验重名 + URL 格式后落 `EngineCards.json`；
- 自定义卡显示 🗑 删除按钮（`AiBtnDangerGhostSm`；内置卡 `Collapsed` 无入口）；
- **切换即回填**：`SwitchTo` 把该卡的协议/地址/模型名/Key/超时写入 `EngineConfig` 并落 INI，
  表单同步刷新；「应用配置」把现场改过的参数**回写当前卡**（切走再切回不丢）；
- 删除当前在用的自定义卡 → 自动回落 Mock 并改写 `ActiveEngineId`，不留悬空配置；
- 页底新增说明条（卡参数与自定义卡落盘位置、内置卡不可删）。

### 三、设计稿与文档同步

- `docs/ui_design_mockups.html`：引擎页 4 卡布局 + 页头「＋ 添加引擎」+ 新增弹窗 `m-add-engine` +
  推理参数默认模型名改 `Qwen/Qwen3-VL-8B-Instruct` + 服务状态 KPI 改 Qwen3-VL-8B；
- `docs/AIris落地指南.md`：§2.1 选型表加 Qwen3-VL-8B（FP8 显存红线）并改商用结论；
  §2.2 补引擎卡层；§2.4 补卡片制说明；§2.5 起服务示例改 Qwen3-VL-8B-FP8 + 验收补"切卡回填"；
  §2.6 补 Qwen3-VL-8B/4B 显存预算；§2.7 补"BF16 超 16GB / vLLM 版本"两条坑；
  **新增 §2.8「添加检测引擎（自定义模型接入·零改代码）」**；
- 注释同步：`IDetectionEngine` / `AuditRecord` / `ConfigModels` / `RunMonitor` / `Recipe` 内
  模型示例文字更新（Qwen3-VL-8B 口径）。

### 四、验证

- 构建 0 error；新类型（`EngineCardDefinition` / `EngineCardStore` / `AddEngineDialog`）经反射确认编入程序集；
- 浅色 / 深色引擎页目检：4 卡一行、许可证胶囊三色（橙=演示 / 红=仅研究 / 绿=Apache）、服务参数小字、
  底部说明正常；
- 物理点击全链路实测：添加引擎（填名/模型名 → 卡片追加 → JSON 落盘）→ 删除（确认弹窗 → 卡片消失 →
  JSON 清空）→ 切 Qwen3-VL-8B（确认弹窗 → 表单自动回填 `openai`/`127.0.0.1:8000`/`Qwen/Qwen3-VL-8B-Instruct`、
  INI 落盘、Mock 卡显示「回落执行中」）→ 切回 Mock 还原现场。

## V0.1.13（2026-11-23）页头图标统一 + 本地工具目录入库排除

### 一、页头标题统一带 Icon（对位设备与集成页的 `⚙ 设备与集成`）

- 配方中心 / 检测引擎 / 审计追溯三页页头标题补上与**顶栏导航胶囊同源**的图标字符：
  `▤ 配方中心`、`🧠 检测引擎`、`▦ 审计追溯`（此前只有设备与集成 ⚙、配方编辑器 ◈ 带图标）；
- 图标直接写成标题文本前缀（与 `⚙ 设备与集成` 同一写法），不新增图标控件与样式键；
  `▤/▦/⚙/◈` 跟随 `AiPageTitle` 的 `ThemeTextFg` 自动换色，🧠 为 emoji 彩色字形（明暗双主题目检通过）；
- 文件头 ASCII 布局注释同步标注图标字符。

### 二、仓库卫生

- `.gitignore` 增加 `.codegraph/`、`.zcode/`、`agent-harness/` 三个本地工具产物目录，
  `git status` 不再长期挂着未跟踪项（不影响构建与运行）。

## V0.1.12（2026-11-23）全页面与弹窗按设计稿 C 方案「熔金流场」逐页整改 + 明暗双主题目检

### 一、宿主组件体系（新增 AiStyles.xaml）

- 新增 `AIris.WPF/Styles/AiStyles.xaml`：卡片 / 页头 / 按钮五档（Primary/Secondary/Ghost/Danger/DangerGhost，含 Sm 小号）/
  输入框 / 下拉框 / 状态胶囊 / KPI 块 / 开关 / 滑块 / 复选框等全部宿主组件样式；按钮统一
  **半高圆角药丸**（圆角 = 实际高度/2，见第九节 PillRadius 转换器）、
  输入高 34 圆角 10、卡片圆角 16，在 `App.xaml` 的 ThemeLight 之后合并；
- **按钮族替换**：页面与弹窗一律使用 `AiBtn*`，弃用库 `FreshButton`（CornerRadius=4 方角是用户反馈
  "按钮太尖锐"的根因）；破坏性主操作用 `AiBtnDanger`，监控 "拿走一个（NG 模拟）" 用 `AiBtnDangerGhostSm`；
- **复选框 / 开关自绘**：库模板走 `Brush.Shell.*` 契约键（深色下错色），改为 Theme* 键自绘；
  开关未选中轨道用 `ThemeBorder` 实色（深色下否则看不出是开关）；
- **主题键扩充**：`ThemePrimaryHover` / `ThemePrimaryPressed` / `ThemeOnPrimary` / `ThemePrimaryGrad` /
  `ThemeStageFootBg` / `ThemePrimaryBorder`，明暗两套字典同键同值语义。

### 二、顶栏与导航胶囊（MainWindow.xaml）

- 导航胶囊 = Icon + 文字，**去掉前缀圆点**；半高圆角药丸、高 30、Padding 0 14、间距 4、水平居中；
  选中白底橙字、hover 白 16%；
- 状态胶囊高 22、三窗钮 32 高、新自绘 `AiTopCloseButton`（hover 红底药丸）；
- 内容区 Margin `20,16,20,20`；顶栏交互元素全部 `WindowChrome.IsHitTestVisibleInChrome` 放行。

### 三、五页按设计稿重写

- **运行监控台**（data-page="monitor"）：左舞台 `*` + 右列 400 双列布局；舞台脚注（分辨率 / fps / 引擎 / 判定说明）；
  NG 告警卡（红描边 + 声光已触发 chip + 详情/重检）；工步序列按设计稿着色（**当前步橙点 + 浅橙底 + 半粗**、
  已完成绿 ✓、未到灰 ○）；运行日志自动滚底；底部演示控制条；检测框三态上色（待补蓝 / OK 绿 / NG 红）；
- **配方中心**（recipe）：4 列卡片网格 + 虚线引导卡哨兵（`RecipeCardVm.IsAddTile` + `CreateAddTile`，
  空位引导"新建配方"）；
- **检测引擎**（engine）：3 列引擎卡（当前引擎橙描边 + 许可证 chip）+ 推理参数 + 服务状态 KPI +
  **就地「测试连接」反馈**（不再弹窗打断，`EngineViewModel` 状态行直显）；
- **审计追溯**（audit）：日期 / 判定筛选 + 4 KPI + Grid 自绘表格（GridViewRowPresenter 按列渲染）+ 空态；
- **设备与集成**（settings）：左 236 设备列表 + **活连接状态点**（`DeviceItem : ViewModelBase` +
  `RefreshStatus()`，绿/橙/灰随实际连接与 Mock 态刷新）+ 右连接参数 + Mock 动作条；
- **配方编辑器**（editor，设计稿 `[vNext]` 必须项落地）：左 236 工步序列 + 中配置/判定 + 画布 440 +
  **300px 右栏 ROI 清单**（旧版清单在画布下方）。

### 四、五弹窗统一整改

- `ConfirmDialog` / `ShotDialog` / `NewRecipeDialog` / `NgDetailDialog` / `RoiFullscreenDialog` 统一口径：
  根底 `ThemePanelBg`（深色跟随宿主）、按钮 `AiBtn*` 药丸、底部按钮区 **上方 1px 分隔线 + 12 上内距 + 右对齐**、
  内容区不再重复标题条标题（标题条已示"存档详情 · SN"/"NG 详情 · 工步 N"）；
- 新建配方向导：按设计稿补**步骤指示器**（18px 圆 + 编号 + 26px 连接线；当前步橙底白字加粗，
  未到步面板底灰字），两步切换联动；
- 存档详情 / NG 详情：所有信息行 `TextWrapping="Wrap"`（长文件名/规则快照不再被裁），
  判定色从 `Brushes.OrangeRed/SeaGreen` 改为 `ThemeNg/ThemeOk`。

### 五、行为与数据修复

- **编辑器进入即自动出画面**：`RecipeEditorViewModel.OnEnter` 置 `PreviewOn=true`
  （旧版要手动点"启动取像"，首屏一片网格，标画入口像坏了）；`StartPreview` 内部判运行态，
  监控检测在跑时复用同源帧，不双开相机；
- **页面 OnLeave 对称收尾**：`PageViewModelBase` 新增 `OnLeave()`，`MainViewModel` 切页时先旧页
  `OnLeave` 再新页 `OnEnter`；编辑器离开即停预览取像（不留空转相机线程与订阅）；
- **空场不再清帧**：`MonitorViewModel.OnFrame` / `RecipeEditorViewModel.OnPreviewFrame` 空场出帧时
  保留上一帧（`img ?? FrameImage`）——透明 Mock 帧叠舞台网格就是"空台面"真实观感，
  "等待画面…"只留给真正无帧/断流；
- **审计截图 flatten 到不透明台面**：`RunMonitor.FlattenForArchive` 把透明 Mock 帧铺到
  `#E8EDF5` + 64px 网格台面再落盘（旧版透明 PNG 在弹窗里一片空白，"缺件 NG"失去追溯价值；
  真实相机帧不透明会整幅覆盖，无副作用）；
- **审计查询倒读修复**：`JsonAuditStore.Query` 改文件尾→头倒读，**最新记录在前**；满 `maxRows=500`
  时截**最旧**而不是最新（旧实现正读 + 截尾，导致新记录永远查不到）。

### 六、验证

- MSBuild `AIris.WPF` 0 error（Debug / AnyCPU，64 位）；
- **明暗双主题全页目检**：运行监控台 / 配方中心 / 配方编辑器 / 检测引擎 / 审计追溯 / 设备与集成，
  对照设计稿 C 方案逐项核过（橙粉渐变顶栏、胶囊导航、大圆角卡片、浅色默认）；
- **弹窗明暗目检**：新建配方向导两步（步骤指示器切换正常）、存档详情、NG 详情、ROI 全屏标画、
  保存成功提示；截图区台面网格可见、按钮区上分隔线到位、标题不重复；
- **物理点击回归**：顶栏 6 导航胶囊、主题切换钮、三窗钮（最小化 / 最大化-还原 / 关闭）、
  编辑器进入自动取像（按钮显"停止取像"）与离开停取像（日志"[预览] 编辑页取像关闭"）全部实测通过；
- 审计页新记录生成后倒序显示在首行，"⋯"存档详情弹窗截图带台面网格。

### 七、清理

- 删除 `Tools/Shots/` 下 210 张调试中间截图，保留被 git 跟踪的 18 张文档配图与基准图。

### 八、屏幕适配（DPI / 窗口比例 / 复用不变形）

- **新增 `AIris.WPF/app.manifest`（Per-Monitor V2 DPI 感知）**：`csproj` 以
  `<ApplicationManifest>` 引用。原工程没有清单，进程是 System DPI Aware——单屏 100% 正常，
  但把窗口拖到 125%/150% 缩放的显示器、主副屏 DPI 不同、或远程会话（向日葵/RDP）时，
  Windows 会对整窗做**位图拉伸**，胶囊圆角、文字、1px 描边全部发虚/变形（"胶囊变尖"的
  环境侧根因）。实测进程 awareness 由 1 变 2（PerMonitorV2），WPF 按 DIP 矢量重绘；
- **胶囊基类改自适应高度**：`AiBtn`/`AiBtnSm`/`AiBtnGhostSm`/`AiInput`/`AiCombo`/`AiChip`/
  `AiSwitch`/`AiSlider` 与顶栏导航胶囊、状态胶囊、三窗钮、主题钮全部 `Height` → `MinHeight`。
  任何 DPI/字体缩放/布局挤压下胶囊只会整体变高，不会被固定行高裁掉内容或压扁
  （圆角如何跟着高度自适应见第九节）；
- **去掉 `SnapsToDevicePixels`**（AiBtn 模板 + 导航胶囊模板各一处）：它会把圆角强制按设备
  像素切台阶，非整数缩放（125%/150%）下正是"胶囊边缘发毛、看着尖"的直接原因；主窗与
  5 个弹窗（Confirm/Shot/NewRecipe/NgDetail/RoiFullscreen）统一加 `UseLayoutRounding="True"`，
  布局对齐设备像素但圆角保持抗锯齿；
- **页面内显式固定高度同步清理**：审计"查询"按钮、演示零件下拉、NG 卡"声光报警已触发"
  徽章、日志 OK/NG 徽章、引擎"测试连接"结果徽章均改 `MinHeight`；
- **验证**：窗口 1920×1040 / 1600×900 / 1200×760（MinSize）三档实测，"暂停检测"按钮
  高度恒为 32 DIP、宽度随窗口不变，布局不挤压变形；设计稿参数对照（导航 30/Padding 0 14、
  按钮 32 与 26、chip 22）。

### 九、胶囊"太尖锐"根因修复（WPF CornerRadius 与 CSS border-radius 语义不同）

- 用户反馈胶囊"太尖锐、和设计图弧度明显不一样"。把设计稿用 Edge 渲染成图、与实机截图
  **同比例放大 6× 并排比对**后定位到根因——不是圆角写小，而是**写大反而变椭圆**：
  · 设计稿 `.btn{border-radius:999px}`：浏览器按"相邻圆角半径之和不得超过边长"的规则
    把所有半径**统一按比例缩小**，最终半径 = 高度/2，端头是**正圆半圆**，顶边/底边
    各留一段水平直边。实测渲染图顶部行宽 / 最大行宽 = **0.675**；
  · WPF `Border.CornerRadius="999"`：按两个方向**分别钳制**（水平→宽/2、垂直→高/2），
    画出来是**椭圆角**——宽按钮两端被拉成长椭圆、收弧太急，视觉上就是"尖锐/橄榄球"。
    同一按钮实测顶部行宽比只有 **0.226**；
- **修复**：新增 `Converters.PillRadiusConverter`（`ActualHeight` → `CornerRadius = 高度/2`），
  资源键 `PillRadius` 注册在 `Styles/AiStyles.xaml`（MainWindow 内再就地注册一份，
  避免 `Window.Resources` 的 StaticResource 解析早于合并字典）。全部药丸模板改为
  `CornerRadius="{Binding ActualHeight, RelativeSource={RelativeSource Self},
  Converter={StaticResource PillRadius}}"`，共 11 处模板绑定：`AiStyles.xaml` 6 处
  （`AiBtn` 主模板 1 处，全部按钮档位 `BasedOn` 共用；`AiChipBase`/`AiChipPlain` 2 处；
  `AiSwitch` 轨道 1 处；`AiSlider` 左右两段轨道 2 处）+ `MainWindow.xaml` 5 处
  （导航胶囊 1、顶栏幽灵钮/关闭钮模板 2、顶栏状态胶囊 2）；
- **为什么不写死半高值**：32 高按钮写 `CornerRadius=16` 在正常字号下正确，但系统字体放大 /
  布局撑高后圆角就不再是半高（实测字号 26 时按钮自动长到 35），药丸退化成圆角矩形。
  绑定 `ActualHeight` 后**高度怎么变圆角都跟着变**，任何 DPI、字体、窗口比例下都是同一个
  正圆药丸——这才满足"基类控件复用不变形"的要求。`CornerRadius` 不参与 Measure/Arrange，
  不会造成布局循环；
- **验证**：同一「暂停检测」按钮在 1920×1040 / 1600×900 / 1200×760 三档窗口实测，
  顶部行宽比 **0.667 / 0.675 / 0.675**，与设计稿渲染值 0.675 一致（修复前 0.226 椭圆）；
  6× 放大并排图弧度完全重合；浅色/深色双主题、监控/配方中心/配方编辑器/检测引擎/
  审计追溯/设备与集成六页目检通过；字号 12→22 时按钮高度恒为 32、字号 26 起自动长高，
  胶囊形状始终成立；
- 顺带修正 `MainWindow.xaml` 头部过期注释：2026-11-22 的 `CornerRadius 7` 短圆角口径
  已作废（当时误判纯药丸"太尖锐"，实际是 WPF 椭圆角造成的），统一改为设计稿半高药丸口径。

### 十、目检脚本 `shot_ui.ps1` 导航坐标修复（audit/settings 截图内容重复）

- **根因**：导航从底部 Dock 收进顶栏并水平居中后，脚本仍用旧窗口内坐标
  （monitor=222 / recipe=352 / engine=481 / audit=619 / settings=749，y=21），实际点到品牌区与
  空白处，`audit.png` 与 `settings.png` 落到同一页面；
- **改为 UIA 动态定位**：按「名称 + `ControlType=RadioButton`」查顶栏胶囊 `BoundingRectangle` 取中心。
  为此导航 `RadioButton` 增加 `AutomationProperties.Name="{Binding Title}"`——原先模板直接绑
  `Icon`/`Title`、控件 `Content` 为空，UIA `Name` 是空串（读屏与自动化工具都取不到名字），
  本项同时修正了导航的无障碍名称；
- **脚本屏幕适配**：进程启动即 `SetProcessDPIAware()`（`GetWindowRect` / `SetCursorPos` / UIA 统一
  物理像素，125%/150% 缩放下不再整体偏移）；启动后 `SW_MAXIMIZE` 统一 1920×1040 目检口径；
  UIA 不可用时回落硬编码基准，并按「导航水平居中 + 当前 DPI」换算（居中偏移不随窗口宽度变）；
- **`-outDir` 参数**：验证时可输出到临时目录，避免覆盖 git 跟踪的 README 文档配图；
- **验证**：全 6 页一次跑通，日志逐页打印 `(uia)` 与真实坐标（682/780/881/982/1089, y=26），
  六张 PNG 哈希两两不同；审计追溯 / 设备与集成 / 配方编辑器目检正确；
- 顺带修正 `MainWindow.xaml` 三窗钮过期注释（关闭钮已是宿主 `AiTopCloseButton`，
  不再用库 `KxTitleCloseButton`）。

## V0.1.11（2026-11-23）配方编辑器 ROI 画布比例对齐监控台 + 全屏标画弹窗 + 帧到达重绘修复

### 一、ROI 画布比例与运行监控台一致（修复 V0.1.10 遗留待办）

- **根因**（两条叠加）：①编辑器画布固定 `Height=240` 铺满整张卡片，形成约 6.7:1 超宽舞台，
  ROI 归一化 0~1000 映射的是整条超宽区，而监控台画面按帧实际像素 4:3 Uniform 内接——
  同一份 ROI 在两处落在画面不同位置；②`RecipeEditorPage` 未订阅 `FrameImage` 变化，
  取像帧到达后舞台比例与 ROI 不重算，坐标口径进一步漂移；
- **新口径**：`RoiViewport` 固定 380 高视口，`KxImageStage` 按**帧实际像素宽高比**
  内接其中并居中（无帧回退 Mock 4:3 = 1280×960；真机换分辨率零改动）——视口放不下自动
  等比缩小、富余自动等比放大，舞台比例恒等于监控台画面比例；ROI 框在编辑器 / 全屏弹窗 /
  监控台三处落在画面同一位置；
- **交互抽取**：`Views\RoiStageController.cs` 承接全部标画交互（拖框移动 / 四角缩放 /
  空白拖画新框 / 数值双向联动 / 订阅帧与 ROI 集合 / 三路联动重绘），页内画布与全屏弹窗
  共用同一份实现，杜绝两套代码漂移；`RecipeEditorPage.xaml.cs` 瘦身为 DataContext glue。
  顺带修好帧到达重绘（控制器订阅 `FrameImage` → 重算舞台尺寸 + 重绘）；
- **布局防溢出**：编辑器右列包 `ScrollViewer`（垂直 Auto / 水平 Disabled），小屏/高缩放时
  整列可滚动，下方数值行不再被挤出窗口。

### 二、全屏标画弹窗（单独开窗，不撑大页面内画布）

- **入口**：ROI 卡标题行新增自绘"全屏标画"图标按钮（四角扩展箭头 Path，方形小钮；
  走 `Theme*` 主题键、`FocusVisualStyle={x:Null}` 清焦点虚线框、hover/pressed 转橙主色，
  与 C 方案胶囊族并排不抢主按钮视觉层级）；MVVM 链路
  `FullscreenRoiCommand → ServiceHub.IHost.ShowRoiFullscreen → AppHost new 窗`；
- **弹窗** `Views\RoiFullscreenDialog.xaml/.cs`：继承库 `ChromeDialogWindow`，默认最大化
  并修正到工作区（`FixMaximizedToWorkArea`，不盖任务栏），保留标题条/系统钮便于退出；
  顶部信息行（实际取像 + 「与监控画面同比例」胶囊 + 工步名 + 操作提示 + 启动取像）、
  大画布、底部选中信息 + X/Y/宽W/高H 数值行 + 退出全屏；
- **同源同步**：弹窗与页内画布共用同一 `RecipeEditorViewModel` 与同一套
  `RoiStageController`——拖框/改数值即时双向同步；`Closed` 里 `Dispose` 控制器
  （摘 VM 订阅 + 舞台事件），防止已关闭窗口被 VM 持续引用；Esc / 标题条 × /
  底部"退出全屏"三种关闭方式（Esc 走基类 `CancelCommand` 口径）。

### 三、主题键

- 新增 `ThemePrimaryFill`（ROI 选中半透明底 + 橡皮筋预览填充）：浅色 `#22F97316`、
  深色同值（深底下自然加深），两套字典同键。

### 四、验证

- MSBuild `AIris.WPF` 0 error（Debug/AnyCPU）；
- 浅色 / 深色双主题实机截图目检：页内画布 4:3 居中、ROI 框位置与监控台同源、
  全屏弹窗大画布比例正确、深色下图标钮/胶囊/数值行全部可读；
- 物理点击回归：全屏按钮开窗 → 拖框移动实测数值同步（X 60→112 回写）→ Esc 关闭 →
  编辑器 ROI 同步刷新；调试拖动未保存，重启后运行数据加载配方文件原值（ROI-A 60,110）。

### 五、文档清理

- 删除 `docs/KxImageStage取像舞台控件方案.md`（设计与键板契约已沉淀在
  `Kaleidoscope.UI\Views\KxImageStage.cs` 头注释，独立方案文档不再维护）；
  README 文档导航/仓库结构注释同步移除该行，调研报告 §10.1 引用改指控件源码头注释。

### 六、调研报告删除 + 落地指南新建 + 设计稿收敛单方案

- **删除 `docs/AIris调研报告.md`**（九章节 + 进度，11404 字），新建 `docs/AIris落地指南.md`
  作为唯一业务/技术事实来源：模型接入四层架构、四协议对照（openai/anthropic/ollama/custom）、
  引擎页配置项与接入验收清单、探活与降级语义、性能预算与已知坑、未完成开发工作清单
  （关键路径 / 硬件接入 / 软件体验收尾，逐项带验收口径）、开发与验收命令、事实来源索引；
- **引用同步**：README（接入段 / 目录树 / 文档导航）、AGENTS.md（唯一事实来源 / 注释规范 /
  铁律 12 / 约定索引 / 冒烟命令）全部改指新指南；主仓 10 个源码文件共 19 处
  「调研报告 §X」历史注释改为落地指南对应章节（`ThirdParty\Kaleidoscope` 两条 §10.2
  注释保留，已在指南开头注明等效契约位置，随下次子模块改动清理）；
- **删除 `docs/branding/`**（A-F 六套 Logo 候选稿 + 预览页）：应用图标已定稿为
  `AIris.WPF\Assets\app.ico`，候选稿不再保留；
- **UI 设计稿重写**（`docs/ui_design_mockups.html`）：从 5 方案 A-E 工作台收敛为落地选定的
  **C 方案「熔金流场」单方案版**，视觉 Token 照抄现有两套主题字典（`ThemeLight/ThemeDark`），
  页面结构对齐 V0.1.11 实况（52px 顶栏导航胶囊 / 4:3 取像画布 / 编辑器画布 + 右栏数值）；
  7 页（6 产品页 + 设计规范）+ 4 弹窗（新建配方向导 / NG 详情 / 审计存档 / 全屏 ROI）可交互，
  明暗一键切换；`[vNext]` 角标标出对现有界面不合理处的重设计，作为后续开发指令：
  ① 监控台检测框三态上色（橙待装 / 绿已装 / 黄虚线等待 / 红 NG）；
  ② 编辑器 ROI 清单与选中数值移入画布右栏（不再压卡片底边）；
  ③ 引擎页「测试连接」就地反馈（在线 ms / 不可达原因，不用翻日志）；
  ④ 设备页左导航项加连接状态点（在线 / 离线 / 未配置）；
  设计规范页给出 Token↔WPF 键对照、控件复用键（先查库再自绘）、状态语义与落地检查清单。
  目检收口：页说明条只在当前页显示；检测标签内收不再压 ROI 标签；引擎页「当前引擎」与日志
  一致（Qwen2.5-VL-7B 在线、Mock 可切换）；Token 逐键对齐两套字典（浅色 Ok/Warn/Ng =
  `#0B7A55/#B45309/#CF4343`、顶栏渐变浅 `#F59E0B→#EC4899` / 深 `#7C2D12→#831843`）；
  新增 URL 直达参数 `?page=&theme=&modal=` 便于单页打印与自动截图。

### 七、README 配图与截图脚本校正

- 「界面速览」的配方编辑器截图按 V0.1.11 新布局重拍（4:3 内接画布居中 + 全屏标画图标钮），
  替换 V0.1.10 的超宽画布旧图；版本徽章 V0.1.9 → V0.1.11；
- `Tools\shot_ui.ps1` 修正：原脚本仍用 V0.1.1 前的底部 dock 坐标，点击全部落空（连拍都是监控台）；
  改顶栏胶囊窗口内坐标 + 窗口原点偏移，并补 `editor`（配方中心 →「编辑」）进入路径；实测
  `editor` 出图正确。

## V0.1.10（2026-11-23）README 全量重写（最新实拍图 + 逐章节对齐 V0.1.9 现状）+ 演示配方 ROI 与 Mock 布局对齐修复

### 一、README 重写（readme skill 流程：事实摸底 → 重拍截图 → 逐章节落稿 → 双脚本核验全 PASS）

- **版本徽章**：V0.1.0-POC → V0.1.9；「检测引擎-留桩待接入」→「可插拔·四协议接入」；
- **界面速览换 6 张最新实拍图**（旧 5 张实为 13:00 拍摄、切页点击坐标失效全成了监控台画面）：
  监控台（全流程 7 步 OK 完成态）/ 配方编辑器（新增，自然语言工步 + ROI 拖拽标画）/ 配方中心 /
  检测引擎（三卡 + 四协议参数 + 服务状态）/ 审计追溯（13 条命中 + 截图规则快照）/ 设备与集成；
- **特性段对齐 V0.1.7~V0.1.9**：补 ROI 拖拽标画（拖框/手柄/拖画）、推理协议层沉库
  `Kaleidoscope.Infer` 四协议、未接入回落可见化（顶栏胶囊/信息行 →Mock/审计 EngineName 如实记录）；
- **「大模型接入（留桩说明）」整节重写为「大模型接入」**：留桩已不存在——HttpDetectionEngine
  已是 InferClient 薄适配；改为四协议部署形态表（自研 /detect、OpenAI 兼容、Anthropic、Ollama
  各带探活端点）+ grounding prompt 与 0~1000 归一化框口径 + 回落语义；
- **文档导航**补 `docs/KxImageStage取像舞台控件方案.md`；**配置段**按 MainSetting.ini 实键核对
  （[Theme] IsDark / [Engine] 九键），删除不存在的笼统描述；
- 核验：`img_inventory.py` RESULT OK（无死引用）+ `check_readme.py` NG=0 WARN=0。

### 二、顺手修复：演示配方 ROI 与 MockScene 布局错位（Mock 全流程此前无法 7 步全 OK）

- **根因**：运行数据配方「电动车控制器 V2.1」的 ROI 在 V0.1.7 调试拖拽后存了盘（ROI-B 被拖到
  (650,260)），与 MockScene 硬编码布局（散热器 (480,280)-(660,500)）错位 → 工步 2 IoU≈0.02 永远
  NG；且工步 3（4 颗 60×60 小螺丝）与工步 2（180×220 散热器）共用 ROI-B 时，IoU≥0.35 对两者
  **数学上不可能同时成立**（小零件对凸包 ROI 的 IoU 上限 ≈0.13）——演示配方从未真正配套；
- **修复**（运行数据 JSON，按 Description「与 Mock 演示布局对齐」的应然状态）：
  ROI-B 回归贴散热器 (470,270,200,240)（IoU≈0.83）；新增 ROI-E 贴 4 颗螺丝凸包 (690,300,170,160)、
  工步 3 RoiId 改指 ROI-E 且 IoU 阈值 0.35→0.10（4 颗全过，matched=4）；ROI-D 贴端子排凸包
  (760,600,170,200)（每颗 IoU=0.40）；ROI-A/ROI-C 本就配套不动；
- **实测**：一键摆齐 → 重检本步 → 工步 1~7 全部 OK 自动推进，「整检通过 · 全流程完成」（OK 7），
  审计落档 8 OK / 5 NG（NG 为修复前真实判定记录，追溯链完整）；
- **遗留待办**（本轮不修）：编辑器 ROI 标画区取像帧（4:3 letterbox 竖条居中）与 ROI 框
  （映射整个超宽舞台）坐标口径错位——V0.1.7 曾验证「垫板出现在 ROI-A 框内」，现状不对齐，
  待查 `Views\FrameRect.cs` 在编辑器舞台（约 6.7:1 超宽）的映射基准。

## V0.1.9（2026-11-22）输入族字色修正：配置框不再像灰色占位文字 + 解码模式下拉补选项

### 一、输入框文字不醒目（用户目检反馈）

- **根因**：`FreshInput/FreshCombo/FreshPwdInput/FreshComboItem` 的前景色统一取库契约键
  `Brush.Fresh.FgMid`，宿主却在两套主题里把它配成 muted 灰（浅色 `#9A8F86`、深色 `#A08FA8`）——
  等于把"用户填写的值/选中的值"当次要说明文字渲染，检测引擎页的协议、解码模式、
  批处理大小读数发灰，和空占位几乎分不出来；
- **修正**：浅色 `#3A3230`、深色 `#EDE6EF`（与两套主题正文同强度）。设计稿 `.tin/.sel`
  的字色本就是主字色，muted 只该留给占位符。改的是同一个契约键，所以全站输入框/下拉/
  密码框/下拉项一次性对齐（引擎/配方编辑/设置/审计筛选/新建配方弹窗）；
- **为什么不逐页改 XAML**：库模板内部用 `DynamicResource Brush.Fresh.FgMid` 写死语义键，
  页级 `Foreground` 改不动下拉的选中值/箭头；键板值才是唯一正解，且两套主题同步换值。

### 二、目检顺带修正：解码模式下拉空白

- `DecodeMode` 绑了 `SelectedItem` 但 ComboBox 没有 `ItemsSource`（红线条目：SelectedItem
  绑字符串时 Items 必须是字符串集合）——框内永远空白、点开无选项。补
  `EngineViewModel.DecodeModeChoices` 三档（hybrid（MTP 优先）/ fast（MTP）/ slow（AR）），
  与 `EngineConfig.DecodeMode` 的 id 映射一一对应；默认值正常回显。

### 三、验证

- MSBuild `AIris.WPF` 0 error；浅色/深色两套主题实机截图目检（`Tools/Shots/v019_engine_light2.png`、
  `v019_engine_dark2.png`）：协议值、`hybrid（MTP 优先）`、批处理 `8` 均为正文强度，
  深色下为亮白；解码模式正常显示且可展开。其它页面输入族共用同一键，同步受益。

## V0.1.8（2026-11-22）引擎切换语义修复：回落可见化 + 状态不再自相矛盾 + 切换生命周期保护

### 一、用户问题：切了引擎 Mock 还在跑、Mock 卡还亮"当前引擎"（真 Bug，非降级设计本身）

- **双"当前引擎"根因**：`EngineViewModel.IsActive` 对 Mock 的判定含 `|| !cur.IsLoaded`——
  选中 HTTP 引擎但探活失败时，Mock 卡与真实引擎卡同时亮橙边+"当前引擎"胶囊，
  用户以为切换没生效。改为严格按当前引擎实例判 Active；回落态单独用
  `Fallback` 属性表达（Mock 卡"回落执行中"，Warn 色胶囊/描边，按钮"切回此引擎"）；
- **降级不可见根因**：`RunMonitor.DetectLoop` 算了 `engineName = _engine.Name + "→Mock"`
  却从未使用（死代码），画面信息行仍写"LocateAnything-3B 0 ms"、审计 `EngineName`
  仍写选中的引擎。改为 `_lastExecName/_lastExecMs` 记录本帧实际执行者：
  信息行显示 `LocateAnything-3B→Mock 0 ms`，判定日志与审计 `EngineName` 同步写
  `X→Mock`（追溯链能看出这单是不是演示替身出的框）；引擎页"单帧耗时"取实际执行耗时；
- **顶栏状态胶囊动态化**：原写死"引擎 在线"，与未接入引擎的事实矛盾；改绑
  `MainViewModel.EngineIndicator`（引擎 在线 / 引擎 回落 Mock / 引擎 未接入），
  订阅 `RunMonitor.StateChanged` 刷新（检测线程事件经 Dispatcher 回 UI 线程）；
- **文案修正**：引擎卡"切换需重载引擎（Mock 演示不中断）"→"（未接入时回落 Mock 演示）"；
  确认弹窗补充"未接入时检测自动回落 Mock 演示（流程不中断，画面信息行会标注 →Mock）"。

### 二、切换引擎的生命周期修复

- **重复探活**：`EngineViewModel.SwitchTo` 先 `engine.Load(cfg)`、`SwapEngine` 内又
  `Load(cfg)`——HTTP 引擎白等两轮同步探活（各 ≤2s）。改为 `SwapEngine` 唯一装载点；
- **旧引擎 Dispose 竞态**：检测线程可能正卡在旧引擎的 HTTP 推理请求里（最长
  `HttpTimeoutMs`），原实现直接 `old.Dispose()` 会撞"请求在飞、client 已释放"。
  新增 `_engineSync + _inUseEngine + _pendingDispose`：切换时若旧引擎在途 → 延迟到
  检测线程本轮收尾（`ReleaseEngineAfterUse`）释放，不阻塞 UI；无在途则立即释放；
  `Dispose()` 收口清理 pending，切回同一实例的场景有防御。

### 三、降级日志节流

- HTTP 引擎持续不可达时，原每帧（300ms）记一条"检测降级"把运行日志刷满；
  `HttpDetectionEngine.Degraded` 加同因 5s 节流（原因变化立即记，同因超 5s 再记一条心跳）。

### 四、验证（构建 + 真机实点 + 截图目检）

- MSBuild 增量构建 0 error；`Tools\click_ui.ps1` 物理点击实点：未接入回落态 →
  切回 Mock → 再切回 LocateAnything，切换链路全通，卡片/顶栏/页头/服务状态一致，无双高亮；
- 明暗两套主题截图目检通过（Warn/Primary/Ok 主题键，无写死色值）；
- 审计 JSONL 实测 `"EngineName":"LocateAnything-3B→Mock"`（切换前记录为
  `"Mock 演示引擎"`），监控台信息行实测 `LocateAnything-3B→Mock 0 ms`；
- 日志节流实测：同一降级原因约 5s 一条，启动链/判定链可读。

## V0.1.7（2026-11-22）ROI 拖拽标画 + 引擎通用协议层（沉库 Infer 五协议）+ JEV 语义决策留口

### 一、配方编辑器 ROI 标画升级：在实际取像上拖拽标定（用户定版需求）

- **取像控件统一（用户指出红框区应对齐主界面取像控件）**：编辑页 ROI 预览从
  纯 Canvas（无帧底抽象框）升级为库 `KxImageStage`（与监控台同控件）+ "启动取像"
  开关——`RunMonitor.StartPreview/StopPreview` 纯预览口（只开相机不出判定，
  相机帧 OnFramePreview 直通 FrameReady；检测运行中调用为无害空操作防双发；
  Start 自动退预览态）；编辑页 PreviewOn/FrameImage（Dispatcher 收口转
  BitmapSource，口径同 MonitorViewModel.OnFrame）；
- **鼠标拖拽三件**（RoiStage.Overlay 上，命中优先级 手柄>已有框>空白）：
  ①拖框移动（起点坐标快照 + Δpx→Δ归一化实时回写）②四角手柄缩放（拖哪角哪角动、
  对角锚定、过角翻转）③空白拖画新框（橡皮筋预览，松手 ≥15×15 归一化落框
  AddRoiAt 自动编号选中，过小防误触放弃）；
- **数值双向联动修复**（旧版数值框改 X/Y/W/H 画布不刷新）：RoiVm INPC 三路
  订阅（选中 ROI 属性 + SelectedRoi 引用 + 集合变化）统一走 RedrawRois；
- **坐标换算抽 FrameRect 共用**（Views\FrameRect.cs）：按帧实际像素宽高求
  Uniform letterbox 内接矩形——监控台旧 4:3 硬编码同步替换（真机换分辨率零改动）；
- **关联缺口一次改干净**（铁律 8）："判定区域"下拉从硬编码 ROI-A~D 改绑
  Rois 集合同源（ChoiceItem，全画面空选项保留）；左侧 ROI 清单选中高亮修复
  （旧 DataTrigger 绑 ContentPresenter.IsSelected 属性不存在恒不触发，改绑
  VM IsSelected + SelectedRoi setter 维护）；
- **沉库 V2.3.7**：KxImageStage 内置 Overlay 构造 `Collapsed+IsHitTestVisible=false`
  且从未翻开（V2.3.6 遗留缺陷——监控台检测框此前实际也没显示出来）改恒可见+可命中，
  `_idle` 空态文本补 IsHitTestVisible=false（居中文本区不吞点击）。

### 二、引擎页功能补完 + 通用推理协议层（沉库 Kaleidoscope.Infer V2.4.0）

- **真 Bug 修复：弹窗返回值断裂**——`ConfirmDialog`/`NewRecipeDialog` 点确认只设
  自定义 `Result` 属性，`ShowDialog() == true` 恒 false：**"切换引擎没反应"的根因**
  （确认弹窗后静默 return），删除确认/新建配方返回值同样隐性失效；改设
  `DialogResult = true`。实测：切换 Mock→Qwen→LocateAnything→Mock 四次全通；
- **沉库 `Kaleidoscope.Infer`**（主库 Infer\ 目录，命名空间 Kaleidoscope.Infer，
  零第三方依赖：JSON 手拼/轻扫 + BCL System.Net.Http + TLS1.2 静态收口，图像
  JPEG byte[] 过接口不引 System.Drawing）：
  - `InferEndpoint`（协议/地址/模型/Key/超时）+ `IInferTransport`/`InferTransportBase`
    （POST/GET 收口，失败转 Ok=false 不抛异常——检测线程 GetResult 口径）；
  - 四视觉协议 transport（信封差异收口，语义统一"图+提示→文本"）：
    **OpenAi**（/v1/chat/completions，image_url=data URI，Bearer）、
    **Anthropic**（/v1/messages，base64 source 块 + x-api-key/anthropic-version 头 +
    system 顶层字段，content[].text 拼接）、**Ollama**（/api/chat stream:false，
    images=**裸 base64 数组**非 data URL）、**CustomJson**（POST /detect 自研契约
    {model,prompts,image_b64}→{ok,detections[]}，调研报告 §10.2 既定，框直出）；
  - `BoxParser`：回包文本 → 0~1000 归一化框。策略①JSON bbox_2d 数组（Qwen2.5-VL
    grounding 默认形态，容 ```json 围栏）②\<box\> 标签（LocateAnything 文本形态两种
    写法）；钳位/端点校正/零面积丢弃；**无置信度字段（语义红线）**；
  - `InferClient` 门面：DetectAsync（三句式 grounding prompt：输出 JSON bbox_2d、
    坐标 0~1000 归一化、只输出 JSON）+ ProbeAsync 探活（openai:/v1/models、
    ollama:/api/tags、custom:/health、anthropic:配置即就绪）；
- **HttpDetectionEngine 桩→薄适配**：持有 InferClient；Load=同步探活（失败不抛
  显示降级态，口径不变）；EngineConfig 加 Protocol/ApiKey（INI [Engine] 落盘；
  引擎卡默认协议注入 locateanything=custom、qwen-vl=openai）；EngineRegistry
  Create 带 cfg 协议初值注入；
- **引擎页 UI**：推理协议下拉（四协议注解部署形态）+ API Key 框 + "测试连接"
  按钮（表单当前值 ProbeAsync 报结果/耗时，空地址友好报错——实测通）+
  Apply 改"落盘+HTTP 引擎热重载重探活"（旧版只落盘不生效）+ 解码模式/批处理
  仅 custom 协议可编辑（其余灰显+提示属服务端参数）。

### 三、JEV 语义决策留口（调研结论：不进生产、不碰判定链）

- **调研结论**：JEV 是 TypeSafe 云端文本决策模型（Decisions API：Choice/Score/Noul
  三题型 + 校准概率）——**无图像输入**（官方"Images not supported (yet)"）、闭源
  无本地权重，与 AIris 全本地离线红线错位；"语义识别"主战场（图→零件框）是
  LocateAnything/Qwen2.5-VL 的职责，JEV 进不去；判定链永远走确定性几何规则。
  **结论：不做生产接入，留三层低成本口子**：
  - 沉库第五协议 `DecisionsTransport`（兼容 TypeSafe /v1/systemone 与 OpenRouter
    /api/alpha/decisions 端点，choice/noul 组包解包）；
  - Core 扩展点 `ISemanticDecisionService`（Choice/Noul 最小模型）+ 默认
    `NullSemanticDecisionService`（恒"未启用"零开销不联网）；RunMonitor 构造可注入；
  - 唯一应用点：审计 NG 原因归纳增强（落 NG 档时问一道 Choice：漏装/错装/位置
    偏移/遮挡/其他 → AuditRecord 新增 `SemanticNote` 可选字段；失败静默不阻断；
    INI `SemanticDecisionEnabled=OFF` 默认关——实测默认关=行为与现状一致）。

### 验证

- MSBuild 整编 0 error（Kaleidoscope/Core/WPF 四工程级联）；
- `Tools\probe_ng_semantic.ps1` 全绿（NG-SEMANTIC-OK）；
- 实点回归（click_ui.ps1 + agent-desktop）：编辑页启动取像→垫板出现在 ROI-A 框内
  （取像与 ROI 同源对齐）→ 点框选中（橙描边+四角手柄+清单高亮+数值跟随 X/Y/W/H）
  → 拖动移框（X 60→735 实测生效）→ 空白拖画新框（落框自动选中）→ 引擎页切换
  弹窗→真切换（卡高亮/副题/协议回填/灰显联动）→ 测试连接（空地址/真实地址两态
  友好降级）→ 明暗主题键全走 Theme* 无写死色。

## V0.1.6（2026-11-22）🧠 引擎图标 + 网格 64px + 空场扫描动效恢复（用户三项定版）

- **导航/页头图标 `⚙`→`🧠`（三处同语义层同步）**：顶栏导航胶囊（EngineViewModel.Icon，
  面包屑同源）+ 检测引擎页页头 + 头注释图示——大脑 = AI 推理引擎语义，与"设备与
  集成"的 ⚙ 齿轮不再撞图标；设置页 ⚙ 保留（设备语义正确）；
- **取像舞台网格步距 18→64px（用户反馈：网格太小）**：MonitorPage 一行
  `GridStep="64"`（控件既有 DP，无需改库）——步距对齐之前 Mock 台面网格口径；
  像素验证：y=520 行 16 条网格线相邻间距逐条 64px 精确命中；
- **空场回无帧空态（用户反馈：没帧时看不到扫描动效）**：根因 = Mock 相机 8fps
  持续出帧，空场透明帧按控件契约（FrameSource 非 null=有帧）停了扫描。修复 =
  `CameraFrame`/`FrameEventArgs` 加 `IsEmptyScene` 标记（真机恒 false，此场景
  天然不存在）→ Mock 空场判定 `IsSceneEmpty()`（真源 = MockScene 单例在场计数
  CountOf；PartLayout 是静态布局表不能当在场判断）→ MonitorViewModel 空场帧
  FrameImage=null 回空态。**双向连拍实锤**：空场 diff=93693（"等待画面…"+扫描
  光带在跑）/ 摆零件后 diff=0（扫描停）——画面上没东西=空态有扫描，有画面=停。

## V0.1.5（2026-11-22）取像显示傻瓜化：全舞台一层网格+扫描（沉库 V2.3.6 帧显示管线 + 扫描联动）

### 全舞台一层网格+扫描（用户反馈：红框抓到画面矩形内双层网格叠加）

- **根因**：Mock 合成帧自画台面装饰（暖白渐变底 + 64px 网格 + 画面内水印）——
  与 KxImageStage 舞台网格两层叠加；真实监控视频不带装饰网格，画面内容层不该有；
- **Mock 帧透明化**（MockCameraSource.Compose）：去台面渐变底/64px 网格/水印，
  只画零件（透明底 32bppArgb；文字抗锯齿 ClearType→AntiAliasGridFit 防透明底
  脏边）——舞台"一层网格+扫描"透底，letterbox 与空态露网格、零件浮在舞台上；
- **Imaging.ToBitmapSource 保 alpha 重写**：弃 GetHbitmap 路线（HBitmap 无 alpha
  语义，透明像素压成黑底）改 LockBits 直拷；**alpha 语义红线（实测教训）**：GDI
  Format32bppArgb=直通 alpha，目标格式必须 `PixelFormats.Bgra32`——喂 Pbgra32
  （预乘）会把半透明像素当预乘值解读，显示叠底溢出爆白（透明帧零件区全糊白）；
  顺带 8fps 高频路径免 GDI 句柄开销；
- **四参数对标设计图核对（不改值）**：舞台底/网格线/扫描色/网格步距（GridStep）
  均为控件 DP 可调，当前宿主键板值与设计稿 `.cam-img` 逐项吻合（浅 #E9EEF8 /
  rgba(80,100,160,.10) 18px / 深 #060B16 / rgba(126,150,190,.10) / 扫描 C 方案
  主色 10%），无需调整。

### 取像控件傻瓜式升级（用户要求：对标 HJVision 封装，外部调用零黑盒负担）

- **库 KxImageStage 内置帧显示管线（Kaleidoscope V2.3.6）**：帧图/空态文本/
  叠加画布 `Overlay`（画面上扫描带下）三件内置——宿主一行绑定即得完整取像显示，
  单图/实时视频通吃（帧源与显示解耦，对标 HJVision VisionPreviewHost 傻瓜式口径）；
- **扫描联动（用户要求，封装内建）**：显示图像/实时视频自动停扫描动效、清帧回
  空态自动恢复——只有初始空态（无帧）才有扫描，外部调用自动保证宿主零接线；
- **MonitorPage 傻瓜式迁移**：手工 Image/空态文本/OverlayCanvas 三件删除，一行
  `FrameSource="{Binding FrameImage}" IdleText="等待画面…"`；叠加框 code-behind
  改取 `Stage.Overlay`（Stage 别名=StageGrid，坐标换算口径零改动）；
- 库侧同轮：双喂帧入口（绑定式 FrameSource / 命令式 ShowFrame/ClearFrame 任意
  线程安全，二选一红线）、IdleText/FrameStretch DP、纯装饰用法零破坏、README
  复用索引与方案文档 3.7 节同步（含验证：浅色屏摄逐位 #E9EEF8 命中/网格透底/
  透明帧零件浮层清晰/有帧连拍 diff=0 扫描停实锤）。

## V0.1.4（2026-11-22）取像舞台控件落地：扫描动效 + 深色舞台（沉 Kaleidoscope 库 V2.3.5，三色可配置）

### 胶囊标签形状统一（用户反馈：页面标签"太尖锐"，同 V0.1.1 顶栏问题）

- **全工程胶囊标签整改（8 处）**：监控台判定胶囊/引擎页引擎状态+卡片状态+许可证/
  配方中心计数+启用中/已停用等手写 `CornerRadius=99/7` Border 全部换成库
  **`KxChip`/`KxChipText`**（Kaleidoscope V2.3.5 新件，CornerRadius=7 圆角矩形档，
  与 StatusChip 药丸档并存、同 Tag 语义）——手写胶囊清零，形状归库口径禁再漂移；
  带状态配色的胶囊改 `BasedOn="{StaticResource KxChip}"` 派生（形状库值、配色宿主）；
  许可证标签直接用 Tag="Warn" 语义档（删手写 WarnDim/Warn 配色对）；

### 取像区舞台化（用户诉求：设计稿扫描动效 + 深色模式舞台观感 + 沉库复用）

- **取像区换库控件 `ui:KxImageStage`**（Kaleidoscope.UI V2.3.5 新件，AIris 反哺）：
  MonitorPage.xaml 取像区 StageGrid（原裸 Grid）替换为取像舞台控件——舞台底 +
  18px 网格底纹 + 主色扫描光带动效（4.2s linear 上→下循环，设计稿 sScan 口径）
  三件装饰内置；控件继承 Grid，三子元素（StageImage/OverlayCanvas/空态）原样保留，
  **MonitorPage.xaml.cs 零改动**（ActualWidth/Height 与 SizeChanged 坐标换算口径不变）；
- **三色可配置（用户要求）**：控件主体颜色（舞台底/网格线）与扫描颜色均为可配置
  DP（`StageBackground`/`GridLineBrush`/`ScanBrush`，默认 null=主题键自动配色、设
  本地值=项目自定义原色）——宿主键板三键即 C 方案口径：深色舞台底 #060B16、
  主蓝灰网格 10%、扫描光带主色 #F97316 渐变（0.46 停靠最亮/92% 渐隐，两板同值）；
- **深色模式修正（本轮痛点）**：此前取像区无背景、深色下透出 ThemePanelBg 紫面板色；
  宿主两板同加 `Brush.Shell.Stage*` 三键后，深色 = 设计稿的深色"相机舞台"
  （#060B16 底 + 网格），浅色 = #E9EEF8 底 + 网格，深浅切换自动跟随；
- **性能护栏（分层窗软渲染）**：库级总闸 `KxShellDefaults.EnableStageScanMotion`
  （缺省 true，一键关全局）+ 实例级 `ScanEnabled`；IsVisible=false/Unloaded 双停
  （BeginAnimation(null)）防空转——最小化/切页实测 CPU 86%→15% 护栏有效；
  **动画帧率降档 `Timeline.SetDesiredFrameRate(anim, 10)`**：验证期实测 60fps 动画
  时钟稳态 ~85-90% 单核（分层窗每 tick 整窗重绘），降 10fps 后稳态 ~50%（动画
  纯增量 ~10%，Mock 合帧/帧流为 V0.1.0 固有 ~40%）——慢位移扫描带肉眼平滑无跳感，
  **通用口径沉库：分层窗软渲染宿主装饰性动画必须设 DesiredFrameRate ≤10fps 量级**；
- 方案文档沉淀 `docs/KxImageStage取像舞台控件方案.md`（摸底事实/层序设计/键板契约/
  实施清单/验证清单，含实施后性能实测修正节）；调研报告追加第十章（开发进度与
  剩余工作六项）；
- 库侧同轮：缺省键板两板各补 3 键（两板键集一致）、README 复用索引场景表登记
  （含适用边界：纯 WPF 适用，HWND airspace 场景不适用）、库 CHANGELOG V2.3.5。

## V0.1.3（2026-11-22）壳圆角体系 + 运行日志系统 + 顶栏 hover 白垫与胶囊居中

### 窗体圆角（用户反馈：窗口化要圆角、全屏不要）

- **主窗窗口化真圆角落地**：MainWindow 根内容包根 Border（`RootShell`，
  CornerRadius=16，C 方案 radius 口径与弹窗卡片 `Fn.ShellRadius` 同值）——
  基类 `ChromeBorderlessWindow` 的分层真圆角三件套（AllowsTransparency + 透明窗底 +
  根 Border 圆角/Clip 联动）此前因宿主根元素是 Grid 而一直处于"纯壳降级"（圆角失效）；
  **根因两处**：①根元素非 Border → 基类 `Content as Border` 解析失败；②Window 级
  `Background="{DynamicResource ThemeWindowBg}"` 本地值覆盖基类 Transparent →
  四角实底直角；修复=删 Window Background 本地值 + 根 Border 设 ThemeWindowBg 兜底；
- **最大化归零 / 还原恢复**：基类 StateChanged 联动（ApplyMaximizedCorner +
  UpdateRootClip）原样生效；XAML 初始 `WindowState="Maximized"` 的 StateChanged
  早于根 Border 解析、基类联动跳过 → MainWindow code-behind Loaded 补一次归零
  （时序补偿，窗口化启动不走本支）；
- **验证**：PrintWindow 四角 alpha + 角部放大目检——窗口化四角圆弧干净、
  最大化四角直角贴满工作区、再最大化归零复现 ✓；

### 弹窗圆角收边（用户反馈：NG 详情弹窗圆角没处理干净）

- **根因=投影被窗矩形裁出四角脏晕**：屏摄（CopyFromScreen）实测弹窗四角圆弧外
  一圈灰色阴影月牙——`KxShellDefaults.ShadowMargin=0`（抄 HJVision 口径）时弹窗
  卡片贴满窗矩形，`Fx.WinShadow`（BlurRadius 24）画在卡片四周的投影被窗裁掉，
  只剩圆弧外月牙区的残余灰晕，白底主窗上看即"圆角脏边"；
- **修复=ShadowMargin 0→14（库 CureLine 缺省口径）**：弹窗骨架根 Grid 恢复
  投影留白，浮层投影完整绘制（四周柔和渐隐），四角弧外纯透明不再有脏晕；
  全部弹窗（NG 详情/新建配方/确认/存档）同基类自动生效；屏摄复验：NG 详情与
  新建配方弹窗四角弧线干净 + 投影自然 ✓；

### 顶栏钮 hover 白垫（用户反馈：🌓/最小化/最大化悬停要对齐导航胶囊效果）

- MainWindow.Resources 新增 `AiTopGhostButton` 顶栏幽灵钮样式：hover 白 20%
  （#33FFFFFF）CornerRadius=7 圆角垫 + 白字（形状同导航胶囊口径），应用于
  🌓 主题切换、最小化 —、最大化 ▢ 三钮；关闭钮保持库 `KxTitleCloseButton`
  红底 hover 不动（警示语义）；物理鼠标实点 hover + PrintWindow 放大目检三钮
  白垫全部生效 ✓；

### README / 文档

- **README 架构图补 ThirdParty/Kaleidoscope 关系**：新增 subgraph
  `KAL["ThirdParty/Kaleidoscope（git submodule）"]`（Kaleidoscope.UI 窗壳/样式 +
  Kaleidoscope 相机适配器/存储/PLC 通讯两卡），主窗 UI 虚线指向壳复用、Core 虚线
  指向真机接入选件；架构说明补"壳与控件复用"条目；语法沿用 id["label"] 引号化
  红线（V0.1.2 教训），静态核对 12 label 全引号化 ✓；
- Tools 新增 `shot_corner_check.ps1`（圆角/hover/弹窗四角回归截图脚本，
  PrintWindow 四角 alpha 检查 + 屏摄角部放大）；

### 日志系统 + 监控台右栏改造（2026-11-22 用户反馈：空白区加日志、状态行收拢、胶囊居中）

- **软件日志系统升级为"文件 + UI 实时流"双出口**：AppLog 新增 LogLine 数据模型 +
  环形缓冲（300 条）+ LineAdded 事件（任意线程触发，UI 订阅方 Dispatcher 收口）+
  Snapshot 首屏回放；落盘链路不变（按天滚动日志），库日志出口（LogSinkInjector）
  自动汇入双出口；
- **Core 层关键节点补日志**（RunMonitor）：最终判定结论（工步/OK-NG/引擎/存档号）、
  配方装载、启动/暂停、引擎切换、整检完成——此前只有相机/引擎/异常进日志，
  判定结论与运行状态不进；
- **运行监控台右栏底部改"运行日志"面板**：原状态行收拢进面板头部（标题 + 状态省略
  截断 + OK/NG 计数同行，不再单独占一行），日志 ListBox 占右栏剩余全部空间
  （右栏 StackPanel→Grid 四行布局），级别着色（WARN 橙/ERROR 红）、新行自动滚到底；
- **【铁坑】布局重入栈溢出（0xC00000FD 崩进程）**：Logs_CollectionChanged 里同步
  ScrollIntoView + UpdateLayout 会造成 UpdateLayout 重入递归（布局中又触发布局）——
  修复=滚动延后一拍 `Dispatcher.BeginInvoke(..., DispatcherPriority.Background)`，
  踢出布局周期再滚；WPF"CollectionChanged 里滚动 ItemsControl"通用红线；
- **顶栏状态胶囊文本四向居中**：固定 Height=26 + Padding 10,0 + 文本
  HorizontalAlignment/VerticalAlignment=Center（原 Padding 10,4 行盒偏移不居中）；
- 验证：日志面板实时滚动（启动链/MockBridge/引擎切换/配方装载/相机启动/运行启停/
  NG 判定全链路可见）+ 状态收拢 + 胶囊居中，PrintWindow 截图目检全过 ✓；

## V0.1.2（2026-11-22）品牌图标定版换全：C 方案「鸢尾绽放」（用户选定）

### 换全三面（exe 资源 / 运行窗口 / 界面品牌位）+ 快捷方式

- **用户从六款候选中选定 C 方案「鸢尾绽放」**（三瓣水滴花 120° 旋转 + 中心瞳点，Iris
  双关的花形表达）；`docs/branding/icons/logo-c-iris-bloom/` 的 7 帧 ICO（16~256）
  拷入 `AIris.WPF\Assets\app.ico`（Assets 目录此前从未落地，本次新建）；
- **① exe 内嵌图标**：csproj 新增 `<ApplicationIcon>Assets\app.ico</ApplicationIcon>`；
  验证：`ExtractAssociatedIcon` 提取 exe 图标 = 鸢尾绽放 ✓（资源管理器/桌面快捷方式/
  任务栏固定显示此面）；
- **② 运行窗口图标（任务栏运行态/Alt-Tab/窗口标题栏）**：MainWindow 根元素新增
  `Icon="/Assets/app.ico"` + csproj `<Resource Include="Assets\app.ico">`——
  【坑】ApplicationIcon 只管 exe 文件图标，**不会自动成 WPF Resource**，缺 Resource
  Include 则 XAML 的 Icon 运行时加载失败；启动实检任务栏 32px 帧显示鸢尾绽放 ✓；
- **③ 顶栏品牌位**：原「Border 半透白底 + ◉ 占位字符」换成鸢尾绽放**同源矢量**
  （Viewbox + Canvas 128：三 Path 各带 120° RotateTransform + 中心 Ellipse r7，
  与转换前 SVG 完全同几何）——去半透垫、白花直接嵌顶栏渐变（对齐 app icon
  「渐变底+白符号」口径，随 Viewbox 无损缩放）；截图目检 26px 白花清晰 ✓；
- **桌面快捷方式**：新建「AI 智瞳.lnk」指向 00_ExeBuild exe（图标继承 exe 内嵌）；
- 弹窗无需逐个设图标：库 ChromeDialogWindow 标题条走 TitleIconChar 设计字形、
  不读 Window.Icon 且弹窗不上任务栏/Alt-Tab；
- **换标经验沉 ui-mockup-studio logo-playbook 第 4 节「换图标=换全」三面清单**
  （exe≠窗口图标两件事 / Resource Include 坑 / 图标缓存重建 / 品牌位占位符必换）；
- **顺带修复：README 架构图 GitHub 渲染异常**——mermaid `subgraph AIris.WPF（MVVM 壳）`
  未引号+全角括号 = parse error（本地 mermaid 10.9.8 对照截图实锤 Syntax error 炸弹图）；
  修复 = subgraph 改 `id["label"]` 形式 + 全部节点 label 引号化；
- **设计资产沉淀**：六款候选 SVG + 选款预览页（preview.html 手写语义版 /
  logo_preview.html 脚本生成版）+ 全款转换资源（icons/ 每款 PNG 512~16 阶梯 + 7 帧 ICO）
  全部落 `docs/branding/`；转换链路已沉 ui-mockup-studio skill V1.4.0（svg2res.py）。

## V0.1.1（2026-11-22）壳重构：菜单收拢进顶栏 + 三窗钮 + README + 控件复用纪律沉淀

### 顶栏两 bug 返工：点击无响应 + 胶囊形状（用户实点反馈）

- **顶栏按钮点击全无响应（根因：WindowChrome 命中区吞点击）**：ChromeBorderlessWindow 的
  WindowChrome.CaptionHeight 区域内，未设 `IsHitTestVisibleInChrome` 的元素点击一律被吞成拖窗
  ——底部 dock 时代按钮在命中区外所以正常，收拢进 52px 顶栏后导航/🌓/三窗钮全哑。修复：
  `CaptionHeight=52`（顶栏全高拖动/双击最大化）+ 顶栏全部交互元素逐个
  `shell:WindowChrome.IsHitTestVisibleInChrome=True`；原 DragMove 事件变死代码删除，
  glyph 同步改走 StateChanged 事件（覆盖"双击顶栏空白"系统最大化通道）；
- **胶囊形状"太尖锐"返工（形状归库口径）**：上轮自绘 `CornerRadius=99` 纯药丸（两端半圆尖弧）
  被否；核实库 `KxLangButton` 与 HJVision 主窗顶栏全钮均为 **CornerRadius=7** 圆角矩形——库形状
  没问题，问题在自绘未复用。AIris 侧改 `BasedOn="{StaticResource KxLangButton}"` 派生
  （AiNavCapsule）：形状/Padding/字号/Cursor 全库值，配色因顶栏橙粉渐变宿主化（未选中白字/
  hover 白 20%/选中白底+主色字反转），RadioButton+GroupName="DockNav" 天然互斥；顶栏静态
  胶囊（引擎/相机在线）CornerRadius 同步 99→7；
- **验证升级：物理鼠标实点回归**（PrintWindow 只能验静态、验不出点击）——新增
  `Tools\click_ui.ps1`（SetCursorPos+mouse_event 物理点击，与真实鼠标同输入路径）+
  agent-desktop 截图链路：菜单五项切换/三窗钮双向切换（glyph 跟随）/主题深浅切换全部实点通过；
- **顺带修复（深色目检抓到的 V0.1.0 遗留）**：审计页 ListView 文字未绑主题键
  （DisplayMemberBinding 默认前景黑）深色下不可见 → ListView `Foreground=ThemeTextFg` +
  GridViewColumnHeader 轻量样式（透明底+主题字色+底线，去 Aero2 白 chrome）+ ListViewItem
  轻量模板（去默认蓝 chrome，hover/选中=ThemePrimaryDim）；【铁坑】ListViewItem 自定义模板
  必须 `GridViewRowPresenter`（Columns 绑 `GridView.ColumnCollection` 附加属性）——误用
  ContentPresenter 只显示 Content.ToString() 整行变类名，实踩自修。

### 壳重构：菜单收拢进顶栏 + 三窗钮（用户定版）

- **底部 Dock 收拢进顶栏菜单栏**：5 个导航项横排进渐变顶栏（选中=白底胶囊+主色字，未选中=白字 hover 白 20%），内容区上移满屏；
- **胶囊效果重做**：原自绘胶囊带着 WPF 默认焦点虚线框（FocusVisual 未清）观感奇怪——重写 ControlTemplate 并 `FocusVisualStyle={x:Null}`，且改用顶栏反转强调（非白底胶囊浮在彩底上）；
- **右上角三窗钮**：最小化 / 最大化切换（▢↔❐ glyph 跟随）/ 关闭，复用库 `KxTitleMin/Max/CloseButton` 样式（hover 内置：关闭红底），View 层 Click 直操 WindowState；
- **README.md 新建**（readme skill 流程：事实摸底→五页新壳截图落 docs/images→骨架落稿→check_readme/img_inventory 双脚本全 PASS）——徽章/快速开始/界面速览图墙/特性/mermaid 架构/大模型接入契约/目录树/文档导航/配置；
- **shot_ui.ps1 坐标更新**：dock 收拢后 navMap 从底部 y=1008 改顶栏 y=26。

### 控件复用纪律沉淀（三层 + 库内多锚点，工具无关）

- **缘由**：主窗导航胶囊漏查库内 `KxLangButton`（RadioButton 胶囊导航形态）自绘 ControlTemplate，还漏清 WPF 焦点虚线框——库里有对应物却没查。用户进一步追问：记忆/宿主 AGENTS.md 都绑定单一工具或单一仓库，换 Agent 工具开发就又失效——所以触发器必须埋进 Kaleidoscope 库本体（随 submodule 走到任何工具、任何宿主）。
- **三层沉淀（文档层）**：
  ① **Kaleidoscope.UI/README.md** 新增「控件复用索引（按场景查）」整节：场景→控件/样式键对照表（窗壳/三窗钮/导航胶囊/Tab/按钮族/输入/状态/卡片/表格/标签/开关/转换器全覆盖）+ 自绘三条件 + grep 检索命令（随库走到每个宿主，人读）；
  ② **Kaleidoscope/AGENTS.md** 铁律 7（新增）：宿主 UI 开工先查索引、库内有对应物直接用/近似形态 BasedOn 再造/确无才自绘且必须登记——AI 视角强制动作（随 submodule 可达）；
  ③ **AIris AGENTS.md** 铁律 10 升级（引用索引 + 自绘三条件）+ 铁律 11 沉本轮 UI 坑（TextBox 垂直 Padding 裁文本 / ComboBox SelectedItem 绑 ComboBoxItem 集合显示空）+ 约定索引表加"开工查库"行；
- **库内多锚点（必经之路层，子仓 V2.3.4，纯文档）**：宿主接入库 UI 的必经动作全是接触点，路标埋进这些文件任何 Agent 工具都绕不开——
  ① 子仓根 **README.md** 新增「宿主项目 UI 接入必读（人 + AI Agent 通用）」节（clone 后第一屏）；
  ② **Themes/ 五字典**文件头注释加路标段（App.xaml 合并字典 + 查键 grep 必开这些文件）；
  ③ **KxShellDefaults / ChromeDialogWindow / ChromeBorderlessWindow** 三类头注释加路标（启动链/建弹窗/建主窗必经）；
- 子仓（kaleidoscope）改动待按 submodule 提交流程推 GitHub，主仓指针下次提交随收。


## V0.1.0（2026-11-22，已推送 a61dc74）

### 项目奠基

- 项目定名：中文「AI 智瞳」/ 英文「AIris」（AI + Iris/虹膜），定位自然语言驱动的通用视觉检测与防错平台，装配防错为首个落地场景；调研报告迁移至 `docs/AIris调研报告.md` 并改写为通用平台口径
- UI 设计稿 `docs/ui_design_mockups.html`（6 页 × 6 弹窗 × 5 方案 × 明暗，33 项核验全 PASS）；用户选定 **C 方案「熔金流场」**（橙粉渐变 #F97316→#EC4899 / 胶囊按钮 / 圆角 16 / 底部 Dock 导航 / 浅色默认）作为落地蓝本
- AGENTS.md 按项目实际情况改写（继承 HuaJiVision 通用纪律：UTF-8 编码 / 构建验证 / 注释规范 / 截图目检 / 共享控件复用 / 改彻底不留兼容包袱；剥离原项目专属内容）
- 技术选型定版：net472 + WPF（SDK 风格 csproj，64 位进程）；Kaleidoscope 库挂 submodule 复用通讯与 UI 控件（`KaleidoscopeUITargetFrameworks=net472` 裁剪）
- 架构定版：AIris.Core（纯逻辑：模型/检测引擎/相机/判定/工步/存储）+ AIris.WPF（MVVM）；检测引擎走 `IDetectionEngine` 唯一接入面（大模型未接入，HTTP 桩 + Mock 三件套演示全流程）

### 软件全功能落地（同轮）

- **仓库骨架**：AIris.sln + AIris.Core/AIris.WPF 双工程 + Kaleidoscope submodule（.gitmodules + Directory.Build.props 裁剪）+ .gitignore（00_ExeBuild/授权文件/日志不入库）
- **Core 全量**：Recipe/StepRule/ROIRect/AuditRecord/EngineConfig/DeviceConfig 模型；`IDetectionEngine` 接口 + MockDetectionEngine（MockScene 联动出框）+ HttpDetectionEngine（HTTP 桩，组包/解析/降级已就绪，服务端未接入）+ EngineRegistry（三卡）；ICameraSource + MockCameraSource（GDI+ 合成俯拍画面，与 PartLayout 同源坐标）+ HikCameraStub；JudgeEngine（ROI-IoU × 数量 × 整检三类语义）；WorkstepEngine（稳定帧累计/推进/NG 挂起/重检）；RunMonitor（采集→检测→判定→工步→审计 编排线程）；RecipeStore(JSON)+JsonAuditStore(JSONL 按天+截图 PNG)+AppSettings(INI)
- **WPF 全量**：主题双字典（C 方案 Token + 91 键库契约键段，浅色默认深色可切）；MainWindow dock 壳（ChromeBorderlessWindow 派生：渐变顶栏 + 底部胶囊导航 + 页面切换）；6 页全功能（运行监控台：画面叠加+工步引导+NG 告警+演示控制 / 配方中心：卡列表 CRUD+启停互斥 / 配方编辑器：工步序列+自然语言预期零件+判定规则+ROI 数值标画预览 / 检测引擎：三卡切换+推理参数+状态 KPI / 审计追溯：筛选+KPI+记录表 / 设备与集成：设备列表+参数表单）；4 弹窗（新建配方两步向导/通用确认/NG 详情/存档详情）
- **HslCommunication 授权部署**：`HslLicense.dat` + `hsl.dat` 从 `E:\Project\HslCommunicationLicense` 拷入 `00_ExeBuild\`（PLC 通讯走 Kaleidoscope PlcNetCommQue 时的授权前提；两文件已在 .gitignore，永不入库）
- **验证闭环**：整编 0 error；冒烟主窗「AI 智瞳」正常；Core 探针全绿（配方落库启用/Mock 出框/判定 OK-NG 语义/稳定帧推进/审计落档查询）；PrintWindow 五页目检（监控台含 NG 告警链路截图、配方中心、引擎页、审计页 10 条真实 NG 记录、设备页）全部与设计稿 C 方案观感对位
- **实踩坑沉淀**（均已修复并回写 AGENTS.md）：①MonitorPage 第三列误写 `Width="1"`（1 像素）而非 `1*`（比例）→ 右列消失；②页面覆写 TextBox 垂直 Padding 致 FreshInput 的 PART_ContentHost 文本被裁 → 全部归零（样式默认垂直 0 + VerticalContentAlignment 居中）；③EnginePage 缺 `InvBoolToVis` 资源声明 → 切页即崩；④初始页 OnEnter 需 LoadRecipe 后手动 TouchCurrent 触发；⑤PS1 无 BOM 写中文必 GBK 乱码（铁律 1 现世报应）
- **回归探针**：`Tools\probe_ng_semantic.ps1`（NG 语义）、`Tools\shot_ui.ps1`（PrintWindow 页面目检，页面 id 逗号分隔）
