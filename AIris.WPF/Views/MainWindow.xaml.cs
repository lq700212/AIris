using System;
using System.Windows;
using AIris.WPF.ViewModels;

namespace AIris.WPF.Views
{
    /// <summary>
    /// 主窗 glue（对位 MVVM 纪律：View 只留 glue，其余全绑 VM）。
    /// 视觉与布局见 MainWindow.xaml 头注释（C 方案顶栏菜单壳）。
    /// 顶栏拖动/双击最大化由 ChromeBorderlessWindow 的 WindowChrome 提供（CaptionHeight=52），
    /// 顶栏交互按钮靠 shell:WindowChrome.IsHitTestVisibleInChrome=True 放行——View 层不再有 DragMove 事件。
    /// </summary>
    public partial class MainWindow : Kaleidoscope.UI.Views.ChromeBorderlessWindow
    {
        private readonly MainViewModel _vm;

        /// <summary>
        /// 分层透明窗开关（基类构造期读取）：**恒定开启**（2026-12-16 圆角定版）。
        ///
        /// 【为什么改恒开】非分层分支在 Windows 10 上只能用 SetWindowRgn 做 1bit
        /// 硬裁剪圆角——16px 圆角在深色桌面上能清晰看到像素阶梯（用户实测反馈
        /// "圆角有毛刺"，库 V2.10.x 已把该限制写进 ChromeBorderlessWindow 类头）。
        /// Win11 虽有 DWM 原生圆角，但本软件现场工控机以 Win10 为主；只有分层窗口
        /// 的圆角由 WPF 合成器绘制，才是**任何系统都抗锯齿**的唯一方案。
        ///
        /// 【性能实测（2026-12-16，i7-13700 16 核 / 2560×1400 / DPI 100%）】
        /// 监控页运行 Mock 相机 2592×1944 @ 8fps + 整页 UI 软件合成：
        /// 进程总 CPU ≈ 0.7%（单核等效 ≈ 10.5%），画面流畅无卡顿。
        /// 早期"分层=单核 50%+"的结论来自 Image+BitmapSource 旧帧路径，KxFrameSurface
        /// 推帧改造后已不成立；若未来帧率/分辨率显著加大，先量了再说，别凭旧笔记关分层。
        ///
        /// 【代价】ClearType 被系统强制降级为灰度抗锯齿（分层窗口的平台限制）：
        /// 12px 中文在 100% DPI 下实测仍清晰（Tools/Shots 目检），仅笔画锐度略降。
        /// 取舍：圆角视觉正确 > 文字亚像素锐度。
        /// </summary>
        protected override bool UseLayeredWindow => true;

        public MainWindow(MainViewModel vm)
        {
            _vm = vm;
            DataContext = vm;
            InitializeComponent();
            // 最大化 glyph 跟随 StateChanged（统一覆盖 Click 与"双击顶栏空白"系统通道两种来源）
            StateChanged += (s, e) => MaxGlyph.Text = WindowState == WindowState.Maximized ? "❐" : "▢";

            // 【窗体圆角时序补偿】XAML 里 WindowState="Maximized" 先于根 Border 解析生效，
            // 基类 ChromeBorderlessWindow 的 StateChanged 联动（最大化圆角归零）此刻
            // RootShell 还没解析出来被跳过——Loaded 补一次归零；窗口化启动不走本支，
            // 还原/再最大化走基类 StateChanged 正常联动（见 MainWindow.xaml 头注释）。
            Loaded += (s, e) =>
            {
                if (WindowState == WindowState.Maximized)
                    RootShell.CornerRadius = new CornerRadius(0);
            };
        }

        // —— 三窗钮（最小化 / 最大化切换 / 关闭）：View 层纯窗口操作，不进 VM ——

        private void Min_Click(object sender, RoutedEventArgs e) { WindowState = WindowState.Minimized; }

        /// <summary>最大化切换（glyph 由 StateChanged 统一跟随）。</summary>
        private void Max_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e) { Close(); }

        /// <summary>
        /// 关窗清理：若此刻正好在播主题揭示过渡（旧主题快照覆盖层 + 柔光带挂在内容根 Panel 上），
        /// 立即撤掉覆盖层——库纪律「窗口关闭 / 离屏截图前调 KxThemeRevealTransition.CancelCurrent()」，
        /// 避免覆盖层随窗口销毁残留到 shader 回调里。
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            Kaleidoscope.UI.Views.KxThemeRevealTransition.CancelCurrent();
            base.OnClosed(e);
        }
    }
}
