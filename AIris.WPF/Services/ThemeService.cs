using System;
using System.Windows;
using System.Windows.Media;
using AIris.Core.Config;
using Kaleidoscope.UI.Views;

namespace AIris.WPF.Services
{
    /// <summary>
    /// 主题热切换（口径对位 HJVision ThemeService）：
    /// 切换 = Application.Resources.MergedDictionaries 整字典替换（ThemeLight ↔ ThemeDark），
    /// 开关持久化 MainSetting.ini [Theme] IsDark（ON/OFF 口径）。
    /// 线程约束：必须在 UI 线程调用（换字典碰 Application.Resources）。
    ///
    /// 【换肤动效（2026-12-30 接入库 V2.11.14）】
    /// 主窗可见时的每次真实切换都先播库件 <see cref="KxThemeRevealTransition"/>
    /// 双向圆形揭示过渡（560ms，圆心自动取顶栏可见的 KxThemeSwitchButton）：
    ///   · 切深色（月亮→太阳）= converge: true 反向收缩：旧浅色快照覆盖整窗，
    ///     从四周向按钮圆心收拢消失、露出新深色主题；旧图上方叠旧按钮底色圆片 +
    ///     SunMoonGlyph 图标镜像，按钮形变全程可见（库 V2.11.12 修正）；
    ///   · 切浅色（太阳→月亮）= converge: false 正向扩散：透明孔从按钮轮廓向外
    ///     推开旧图，边缘带一圈“新主题主色”柔光带铺满整窗；
    /// 揭示只负责整窗换色，顶栏按钮自己继续把 0.64s 太阳/月亮形变做完
    /// （光芒外扩缩短 + 圆放大成满月并行 0.46s → 满月变月牙 0.18s，库 V2.11.14）。
    /// 启动恢复（AttachStore）/ 窗口未显示或最小化时库返回 false，
    /// 自动回落到直接换字典 ApplyCore（启动阶段不播动画）。
    /// </summary>
    public static class ThemeService
    {
        private static IniFile _store;

        /// <summary>启动链早期调用：绑定 INI 存储并按存档恢复明暗（主窗尚未显示，不播揭示过渡）。</summary>
        public static void AttachStore(IniFile ini)
        {
            _store = ini;
            SetDark(ini != null && ini.ReadFlag("Theme", "IsDark", false));
        }

        public static bool IsDark { get; private set; }

        /// <summary>
        /// 切换到深/浅主题并写 INI。
        /// 方向决定揭示过渡：切深色 = 反向收缩（converge: true），切浅色 = 正向扩散（false）。
        /// 库返回 true 表示已播过渡且回调 ApplyCore 已被库同步调用（主题字典已换），直接返回即可。
        /// </summary>
        public static void SetDark(bool dark)
        {
            bool changed = dark != IsDark;
            if (changed
                && KxThemeRevealTransition.TryPlayForApplication(
                    () => ApplyCore(dark),
                    ResolveRevealAccent,
                    converge: dark))
            {
                return; // 揭示过渡已启动并完成换肤（applyTheme 在库内同步回调）
            }
            ApplyCore(dark);
        }

        /// <summary>
        /// 真正换主题字典 + 落 INI。由 SetDark 直接调用，或作为揭示过渡的 applyTheme
        /// 回调在换肤瞬间被库同步调用（此时库已拍好旧主题快照，换字典不会闪屏）。
        /// </summary>
        private static void ApplyCore(bool dark)
        {
            IsDark = dark;
            var dicts = Application.Current.Resources.MergedDictionaries;
            // 定位当前宿主主题字典（Source 以 ThemeLight/ThemeDark 结尾的那条），整条替换
            for (int i = 0; i < dicts.Count; i++)
            {
                var src = dicts[i].Source;
                if (src != null && (src.OriginalString.Contains("/ThemeLight.xaml") || src.OriginalString.Contains("/ThemeDark.xaml")))
                {
                    var next = new ResourceDictionary
                    {
                        Source = new Uri("pack://application:,,,/AIris.WPF;component/Styles/" + (dark ? "ThemeDark.xaml" : "ThemeLight.xaml"))
                    };
                    dicts[i] = next;
                    break;
                }
            }
            if (_store != null) _store.WriteFlag("Theme", "IsDark", dark);
        }

        /// <summary>
        /// 揭示过渡柔光带主色：换肤之后由库调用，取新主题的 ThemePrimary
        /// （C 方案品牌橙 #F97316，浅深两套同值）；取不到时给同值兜底，避免库回落默认紫。
        /// </summary>
        private static Color ResolveRevealAccent()
        {
            var app = Application.Current;
            var brush = app != null ? app.TryFindResource("ThemePrimary") as SolidColorBrush : null;
            return brush != null ? brush.Color : Color.FromRgb(0xF9, 0x73, 0x16);
        }
    }
}
