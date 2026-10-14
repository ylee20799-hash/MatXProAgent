using System.Windows;
using System.Printing;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using System.ComponentModel;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;


namespace AE.MatX.Startup.Test
{
    /*****************************************************************************
    ///类名称:    TestCodeWindow
    ///功能描述:  TestCodeWindow.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// TestCodeWindow.xaml 的交互逻辑
    /// </summary>
    public partial class TestCodeWindow : Window
    {
        //public TestCodeWindow()
        //{
        //    InitializeComponent();
        //    DataContext = new TestCodeWindowViewModel();
        //    ObservableCollection<TreeNodeBase> TreeNodes = new();
        //    SpinCoatStartModel spinCoatStartViewModel = new();
        //    LoopModel loopViewModel1 = new();
        //    loopViewModel1.Children.Add(new LoopModel());
        //    loopViewModel1.Children.Add(new SpinCoatStartModel());
        //    TreeNodes.Add(spinCoatStartViewModel);
        //    TreeNodes.Add(loopViewModel1);
        //    List<TreeNodeBase> removeTypeNodes = TreeHelper<LoopModel>.RemoveTypeNodes(TreeNodes);
        //    //Console.WriteLine();
        //    Window window = new();
        //    window.Show();
        //GenerateFishboneDiagram(6);
        //}

        //private void TreeView_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        //{

        //    if (!e.Handled)
        //    {
        //        e.Handled = true;
        //        var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
        //        {
        //            RoutedEvent = UIElement.MouseWheelEvent,
        //            Source = sender
        //        };
        //        var parent = ((Control)sender).Parent as UIElement;
        //        parent?.RaiseEvent(eventArg);
        //    }
        //}


        //private const double MainBoneLength = 600;
        //private const double BranchLength = 200;
        //private const double NodeSpacing = 100;
        //private const double CanvasCenterY = 400;


        //public TestCodeWindow() => InitializeComponent();

        //private void Generate_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!int.TryParse(InputBox.Text, out int n) || n <= 0)
        //    {
        //        MessageBox.Show("请输入正整数"); return;
        //    }
        //    Draw(n);
        //}

        ///// <summary>
        ///// 根据节点数量动态绘制鱼骨图
        ///// </summary>
        ///// <param name="count">鱼骨节点数</param>

        //private void Draw(int count)
        //{
        //    #region 1. 清空画布
        //    FishCanvas.Children.Clear();
        //    #endregion

        //    #region 2. 可伸缩参数
        //    double headLength = 40;      // 鱼头水平长度
        //    double tailLength = 40;      // 鱼尾水平长度
        //    double stepUnit = 120;      // 每增加一个节点主骨伸长量
        //    double boneLength = 150;      // 鱼骨斜线长度
        //    double shortLine = 10;   // 新增短横线长度
        //    double y0 = FishCanvas.Height / 2;   // 主骨垂直位置
        //    #endregion

        //    #region 3. 计算关键水平坐标
        //    double xStart = 50;                          // 鱼头尖端
        //    double xFirstBone = xStart + headLength;     // 第一根鱼骨分叉点
        //    double xEndMain = xFirstBone + count * stepUnit + stepUnit; // 主骨理论终点
        //    double xTail = xEndMain + tailLength;          // 鱼尾再往后拉长一节
        //    #endregion

        //    #region 4. 画鱼头（使用SVG图形）
        //    // 创建SVG路径
        //    var headPath = new Path
        //    {
        //        Data = Geometry.Parse("M0.6,21.03 L13.32,1.65 C15.3,-1.37 20,-0.97 20,3.65 V42.42 C20,46.03 15.31,47.43 13.32,44.43 L0.6,25.02 C-0.2,23.81 -0.2,22.24 0.6,21.03 Z"),
        //        Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#71AAE0")),
        //        Stretch = Stretch.Uniform,
        //        Width = 20,   // SVG原始宽度
        //        Height = 46.05, // SVG原始高度
        //        RenderTransform = new ScaleTransform(3, 3) // 放大1.5倍以适应画布
        //    };

        //    // 设置位置（鱼头尖端对准xStart）
        //    Canvas.SetLeft(headPath, xStart + 20); // 向左偏移使尖端对准xStart
        //    Canvas.SetTop(headPath, y0 - 69);      // 垂直居中
        //    FishCanvas.Children.Add(headPath);
        //    #endregion

        //    #region 5. 画主骨（水平黑线）
        //    var mainBone = new Line
        //    {
        //        X1 = xFirstBone,
        //        Y1 = y0,
        //        X2 = xEndMain,
        //        Y2 = y0,
        //        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#71AAE0")),
        //        StrokeThickness = 4
        //    };
        //    FishCanvas.Children.Add(mainBone);
        //    #endregion

        //    var tailPath = new Path
        //    {
        //        Data = Geometry.Parse("M0.6,21.03 L13.32,1.65 C15.3,-1.37 20,-0.97 20,3.65 V42.42 C20,46.03 15.31,47.43 13.32,44.43 L0.6,25.02 C-0.2,23.81 -0.2,22.24 0.6,21.03 Z"),
        //        Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#71AAE0")),
        //        Stretch = Stretch.Uniform,
        //        Width = 20,   // SVG原始宽度
        //        Height = 46.05, // SVG原始高度
        //        RenderTransform = new TransformGroup
        //        {
        //            Children = new TransformCollection
        //    {
        //        //new ScaleTransform(1.5, 1.5), // 放大1.5倍
        //        new RotateTransform(180)       // 旋转180度使尖端向右
        //    }
        //        }
        //    };

        //    // 设置位置（鱼尾尖端对准xTail）
        //    Canvas.SetLeft(tailPath, xTail -21); // 向右偏移使尖端对准xTail
        //    Canvas.SetTop(tailPath, y0 + 23);     // 垂直居中
        //    FishCanvas.Children.Add(tailPath);

        //    #region 7. 逐根画鱼骨、节点圆、文字
        //    for (int i = 1; i <= count; i++)
        //    {
        //        /* 7.1 当前鱼骨分叉点（圆心位置） */
        //        double xm = xFirstBone + i * stepUnit;

        //        /* 7.2 计算鱼骨末端（仅用于画斜线） */
        //        bool up = i % 2 == 1;                      // 上下交替
        //        double angle = up ? 75 : -75;              // 向右张开
        //        double rad = angle * Math.PI / 180;
        //        double xe = xm + boneLength * Math.Cos(rad);
        //        double ye = y0 + boneLength * Math.Sin(rad);

        //        /* 7.4 中心点 */
        //        double xc = (xm + xe) / 2;
        //        double yc = (y0 + ye) / 2;

        //        // 根据单双数决定颜色
        //        string boneColor = i % 2 == 1 ? "#156082" : "#FFC000";

        //        /* 7.3 画斜线（分叉点 → 末端） */
        //        var bone = new Line
        //        {
        //            X1 = xm,
        //            Y1 = y0,
        //            X2 = xe,
        //            Y2 = ye,
        //            Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //            StrokeThickness = 2
        //        };
        //        FishCanvas.Children.Add(bone);

        //        /* 7.6 末端短横线（水平向右再伸10） */
        //        var endShort = new Line
        //        {
        //            X1 = xe,
        //            Y1 = ye,
        //            X2 = xe + shortLine,
        //            Y2 = ye,
        //            Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //            StrokeThickness = 2
        //        };
        //        FishCanvas.Children.Add(endShort);

        //        /* 7.8 中心短横线（方向与鱼刺一致） */
        //        double xs = xc + shortLine;
        //        double ys = yc + shortLine;
        //        var centerShort = new Line
        //        {
        //            X1 = xc,
        //            Y1 = yc,
        //            X2 = xs,
        //            Y2 = yc,
        //            Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //            StrokeThickness = 2
        //        };
        //        FishCanvas.Children.Add(centerShort);

        //        /* 7.9 中心小圆点 */
        //        var centerDot = new Ellipse
        //        {
        //            Width = 4,
        //            Height = 4,
        //            Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //        };
        //        Canvas.SetLeft(centerDot, xc - 2);
        //        Canvas.SetTop(centerDot, yc - 2);
        //        FishCanvas.Children.Add(centerDot);

        //        /* 7.4 节点圆（放在分叉点，即主骨与鱼骨交汇处） */
        //        const double r = 18;
        //        var node = new Ellipse
        //        {
        //            Width = r * 2,
        //            Height = r * 2,
        //            Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //            StrokeThickness = 1
        //        };
        //        Canvas.SetLeft(node, xm - r);   // 圆心对准分叉点
        //        Canvas.SetTop(node, y0 - r);
        //        FishCanvas.Children.Add(node);

        //        /* 7.5 圆内数字提示 */
        //        var num = new TextBlock
        //        {
        //            Text = i.ToString(),
        //            FontSize = 14,
        //            FontWeight = FontWeights.Bold,
        //            Foreground = Brushes.White
        //        };
        //        num.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        //        Canvas.SetLeft(num, xm - num.DesiredSize.Width / 2);
        //        Canvas.SetTop(num, y0 - num.DesiredSize.Height / 2);
        //        FishCanvas.Children.Add(num);

        //        /* 7.6 不可编辑文字（仅用 TextBlock 展示） */
        //        var label = new Label
        //        {
        //            Content = $"{i}",
        //            FontSize = 14,
        //            Width = 80,
        //            Height = 28,
        //            HorizontalAlignment = HorizontalAlignment.Center,
        //            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //        };
        //        double labelX1 = xm + 28;            
        //        double labelY1 = up ? y0 + 60                       
        //                           : y0 - 85;       
        //        Canvas.SetLeft(label, labelX1);
        //        Canvas.SetTop(label, labelY1);
        //        FishCanvas.Children.Add(label);

        //        /* 7.6 圆角蓝色方块 + 白字居中（零 CornerRadius 报错） */
        //        var border = new Border
        //        {
        //            Width = 110,
        //            Height = 36,
        //            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boneColor)),
        //            CornerRadius = new CornerRadius(4),   // 圆角
        //            BorderThickness = new Thickness(0)
        //        };

        //        var txt = new TextBlock
        //        {
        //            Text = $"{i}",
        //            FontSize = 14,
        //            Foreground = Brushes.White,
        //            TextAlignment = TextAlignment.Center,
        //            VerticalAlignment = VerticalAlignment.Center,
        //            HorizontalAlignment = HorizontalAlignment.Center
        //        };

        //        border.Child = txt;   // 把文字放进圆角边框

        //        double labelX = xm + 48;
        //        double labelY = up ? y0 + 127 : y0 - 163;
        //        Canvas.SetLeft(border, labelX);
        //        Canvas.SetTop(border, labelY);
        //        FishCanvas.Children.Add(border);
        //    }
        //    #endregion

        //    #region 8. 自动扩展画布宽度，防止尾部被截断
        //    FishCanvas.Width = xTail + 100;
        //    #endregion


        /// <summary>
        /// 初始化测试代码窗口的新实例
        /// </summary>
        public TestCodeWindow()
        {
            InitializeComponent();
            DataContext = new TestCodeWindowViewModel();
        }
        //private void Generate_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!int.TryParse(InputBox.Text, out int n) || n <= 0)
        //    {
        //        MessageBox.Show("请输入正整数");
        //        return;
        //    }
        //    var vm = (TestCodeWindowViewModel)DataContext;
        //    vm.Count = n;      // 仅更新数量
        //    vm.Reload();       // 手动触发重载
        //    vm.FishVisible = true;   // ← 让鱼刺区域显示
        //}
        //private void Generate_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!int.TryParse(InputBox.Text, out int n) || n <= 0)
        //    {
        //        MessageBox.Show("请输入正整数"); return;
        //    }
        //    var vm = (TestCodeWindowViewModel)DataContext;
        //    vm.Count = n;
        //    vm.Reload();
        //    vm.FishVisible = true;   // 触发 Loaded 事件，动画开始
        //}

        /// <summary>
        /// 生成点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private async void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(InputBox.Text, out int n) || n <= 0)
            {
                MessageBox.Show("输正整数");
                return;
            }
            var vm = (TestCodeWindowViewModel)DataContext;
            vm.Count = n;
            vm.Reload();
            vm.FishVisible = true;

            await vm.AnimateFishboneSmoothAsync();
            
        }
    }
}
