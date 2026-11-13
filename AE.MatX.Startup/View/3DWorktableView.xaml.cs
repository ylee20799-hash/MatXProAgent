using System.Windows;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Windows.Media.Animation;

namespace AE.MatX.Startup.View
{

    /*****************************************************************************
    ///类名称:    BoolToVisibilityConverter
    ///功能描述:  提供布尔值目标可见性转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供布尔值目标可见性转换器的数据转换
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => (bool)value ? Visibility.Visible : Visibility.Collapsed;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => (Visibility)value == Visibility.Visible;
    }

    /*****************************************************************************
    ///类名称:    InverseBoolToVisibilityConverter
    ///功能描述:  提供逆向布尔值目标可见性转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供逆向布尔值目标可见性转换器的数据转换
    /// </summary>
    public class InverseBoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => !(bool)value ? Visibility.Visible : Visibility.Collapsed;
        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => (Visibility)value != Visibility.Visible;
    }
    /*****************************************************************************
    ///类名称:    _3DWorktableView
    ///功能描述:  _3DWorktableView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// _3DWorktableView.xaml 的交互逻辑
    /// </summary>
    public partial class _3DWorktableView : UserControl, IDisposable
    {
        /// <summary>
        /// 获取或设置孔位96集合
        /// </summary>
        public static List<int> Well96Collection { get; } = Enumerable.Range(1, 96).ToList();
        /// <summary>
        /// 获取或设置孔位6集合
        /// </summary>
        public static List<int> Well6Collection { get; } = Enumerable.Range(1, 6).ToList();
        /// <summary>
        /// 获取或设置孔位12集合
        /// </summary>
        public static List<int> Well12Collection { get; } = Enumerable.Range(1, 12).ToList();
        /// <summary>
        /// 获取或设置正方形16
        /// </summary>
        public static List<int> Square16 { get; } = Enumerable.Range(1, 16).ToList();
        /// <summary>
        /// 获取或设置正方形8
        /// </summary>
        public static List<int> Square8 { get; } = Enumerable.Range(1, 8).ToList();

        /// <summary>
        /// 初始化3数据工作台视图的新实例
        /// </summary>
        public _3DWorktableView()
        {
            InitializeComponent();
            InitializeDragEvents();
             this.Loaded += (s, e) => 
    {
        Canvas.SetLeft(LeftPanel, 0);
        Canvas.SetTop(LeftPanel, 0);
        Canvas.SetLeft(SlidePanel, 10); // 滑出面板在左侧面板右侧
        Canvas.SetTop(SlidePanel, 0);
    };
            viewPort3d.Camera.LookDirection = new Vector3D(-23.324, 5422.413, -10962.841);
            viewPort3d.Camera.UpDirection = new Vector3D(-0.002, 0.147, 0.99);
            viewPort3d.Camera.Position = new Point3D(781.475, -1374.693, 2775.332);
        }

        /// <summary>
        /// 3数据工作台视图响应已卸载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void _3DWorktableView_OnUnloaded(object sender, RoutedEventArgs e)
        {
            // 台面模型由 WorkTableModelCache 统一提供并已冻结，此处无需释放
        }

        /// <summary>
        /// 保存已释放
        /// </summary>
        private bool _disposed = false;
        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        /// <param name="disposing">释放中</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    viewPort3d?.Children.Clear();
                }
                _disposed = true;
            }
        }

        /// <summary>
        /// 根节点滚动已加载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void rootScroll_Loaded(object sender, RoutedEventArgs e) => UpdateScale();
        /// <summary>
        /// 根节点滚动大小已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void rootScroll_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateScale();

        /// <summary>
        /// 更新缩放
        /// </summary>
        private void UpdateScale()
        {
            double availW = rootScroll.ViewportWidth;   
            double availH = rootScroll.ViewportHeight;

            if (availW <= 0 || availH <= 0) return;

            double scale = Math.Min(availW / 1096, availH / 348);
            scale = Math.Min(scale, 1.0);   

            worktableCanvas.LayoutTransform = new ScaleTransform(scale, scale);
        }

        /// <summary>
        /// 按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            viewPort3d.Camera.LookDirection = new Vector3D(-23.324, 5422.413, -10962.841);
            viewPort3d.Camera.UpDirection = new Vector3D(-0.002, 0.147, 0.99);
            viewPort3d.Camera.Position = new Point3D(781.475, -1374.693, 2775.332);
        }

        /// <summary>
        /// 保存是否面板打开
        /// </summary>
        private bool _isPanelOpen = false;

        /// <summary>
        /// 保存是否因拖拽开始而暂时禁止鼠标进入自动展开
        /// </summary>
        private bool _suppressPanelAutoShow;

        /// <summary>
        /// 鼠标进入左侧面板时显示滑出面板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeftPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            // 收起动画会让左侧按钮从鼠标下扫过，此时不能再次自动弹出面板。
            if (!_isPanelOpen && !_suppressPanelAutoShow)
            {
                ShowSlidePanel();
            }
        }

        /// <summary>
        /// 鼠标离开左侧面板时恢复自动展开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeftPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            _suppressPanelAutoShow = false;
        }

        /// <summary>
        /// 将可拖拽的容器注册鼠标按下事件，以在拖动开始时隐藏滑出面板
        /// </summary>
        private void InitializeDragEvents()
        {
            var draggableContainers = new[]
            {
                //NinetySixWell,
                //SixWell,
                //TwelveWell,
                FiftyTipBox,
                TwoHunTipBox,
                OneThTipBox
            };

            foreach (var container in draggableContainers)
            {
                container.PreviewMouseLeftButtonDown += Container_PreviewMouseLeftButtonDown;
            }
        }
        /// <summary>
        /// 拖动开始时隐藏滑出面板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Container_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // 拖动期间禁止面板因鼠标扫过左侧按钮而自动展开，直到鼠标离开左侧边缘。
            if (_isPanelOpen)
            {
                _suppressPanelAutoShow = true;
            }
            HideSlidePanel();
        }
        /// <summary>
        /// 鼠标按下回去隐藏箭头
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeftPanelArrow_Click(object sender, RoutedEventArgs e)
        {
            HideSlidePanel();
        }
        /// <summary>
        /// 鼠标离开滑出面板时隐藏滑出面板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SlidePanel_MouseLeave(object sender, MouseEventArgs e)
        {

            var mousePos = e.GetPosition(SlidePanel);
            var slidePanelBounds = new Rect(0, 0, SlidePanel.ActualWidth, SlidePanel.ActualHeight);

            if (!slidePanelBounds.Contains(mousePos))
            {
                // 再检查鼠标是否在左侧面板上
                var leftPanelPos = e.GetPosition(LeftPanel);
                var leftPanelBounds = new Rect(0, 0, LeftPanel.ActualWidth, LeftPanel.ActualHeight);

                if (!leftPanelBounds.Contains(leftPanelPos))
                {
                    HideSlidePanel();
                }
            }
        }
        /// <summary>
        /// 执行按钮的动画效果
        /// </summary>
        private void ShowSlidePanel()
        {
            _isPanelOpen = true;

            // 显示滑出面板
            SlidePanel.Visibility = Visibility.Visible;

            // 移动左侧面板到滑出面板右侧
            MoveLeftPanelToRight();

            // 改变箭头方向
            LeftPanel.Content = "‹";

            // 淡入动画效果
            var animation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.2)
            };

            SlidePanel.BeginAnimation(OpacityProperty, animation);
        }
        /// <summary>
        /// 隐藏按钮的动画效果
        /// </summary>
        private void HideSlidePanel()
        {
            if (!_isPanelOpen) return;

            _isPanelOpen = false;

            // 改变箭头方向
            LeftPanel.Content = "›";

            // 淡出动画
            var animation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.2)
            };

            animation.Completed += (s, e) =>
            {
                SlidePanel.Visibility = Visibility.Collapsed;
                MoveLeftPanelToLeft();
            };

            SlidePanel.BeginAnimation(OpacityProperty, animation);
        }
        /// <summary>
        /// 滑出容器面板移动到右侧
        /// </summary>
        private void MoveLeftPanelToRight()
        {
            // 使用动画将左侧面板移动到滑出面板右侧
            var animation = new DoubleAnimation
            {
                To = SlidePanel.Width,
                Duration = TimeSpan.FromSeconds(0.2),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            LeftPanelTranslateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
        }
        /// <summary>
        /// 隐藏容器面板移动到右侧
        /// </summary>
        private void MoveLeftPanelToLeft()
        {
            // 使用动画将左侧面板移回最左侧
            var animation = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromSeconds(0.2),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            LeftPanelTranslateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
        }
    }
}
