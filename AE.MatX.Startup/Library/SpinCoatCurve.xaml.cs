using System.Windows;
using System.Windows.Media;
using WindowBusiness.Model;
using System.Windows.Shapes;
using System.Windows.Controls;
using WindowBusiness.Utillity;
using AE.MatX.Model.Models.Command;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    SpinCoatCurve
    ///功能描述:  SpinCoatCurve.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// SpinCoatCurve.xaml 的交互逻辑
    /// </summary>
    public partial class SpinCoatCurve : UserControl
    {

        /// <summary>
        /// 初始化旋涂涂膜曲线的新实例
        /// </summary>
        public SpinCoatCurve()
        {
            InitializeComponent();
            segments = new List<MotionSegment>();
            VariableList = new ObservableCollection<SpinCoterParam>();
            EventAggregatorContainer.Instance2.GetEvent<SpinCoatParaEvent>().Subscribe(Draw);
        }

        /// <summary>
        /// 保存变量列表属性
        /// </summary>
        public static readonly DependencyProperty VariableListProperty =
            DependencyProperty.Register("VariableList", typeof(ObservableCollection<SpinCoterParam>), typeof(SpinCoatCurve), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置变量列表
        /// </summary>
        public ObservableCollection<SpinCoterParam> VariableList
        {
            get => (ObservableCollection<SpinCoterParam>)GetValue(VariableListProperty);
            set => SetValue(VariableListProperty, value);
        }

        // 参数类
        /*****************************************************************************
        ///类名称:    MotionSegment
        ///功能描述:  封装运动段分组的数据及相关操作
        ///创建作者:  许飞龙
        ///创建时间:  2026-10-14
        ///修改描述:  补充代码注释
        ///修改作者:  许飞龙
        ///修改日期:  2026-10-14
        ///版权所有(c):四川高熵科技有限公司
        *****************************************************************************/
        /// <summary>
        /// 封装运动段分组的数据及相关操作
        /// </summary>
        public class MotionSegment
        {
            /// <summary>
            /// 获取或设置目标速度
            /// </summary>
            public double TargetVelocity { get; set; }  // 目标速度
            /// <summary>
            /// 获取或设置时间
            /// </summary>
            public double Time { get; set; }            // 保持时间(秒)
            /// <summary>
            /// 获取或设置加速度
            /// </summary>
            public double Acceleration { get; set; }    // 加速度/减速度
            /// <summary>
            /// 获取或设置是否加速度
            /// </summary>
            public bool IsAcceleration { get; set; }    // true=加速, false=减速

            /// <summary>
            /// 获取或设置启动时间
            /// </summary>
            public double StartTime { get; set; }       // 开始时间
            /// <summary>
            /// 获取或设置结束时间
            /// </summary>
            public double EndTime { get; set; }         // 结束时间
            /// <summary>
            /// 获取或设置启动速度
            /// </summary>
            public double StartVelocity { get; set; }   // 开始速度
            /// <summary>
            /// 获取或设置结束速度
            /// </summary>
            public double EndVelocity { get; set; }     // 结束速度
        }

        /// <summary>
        /// 保存分段
        /// </summary>
        private List<MotionSegment> segments;

        /// <summary>
        /// 绘制
        /// </summary>
        /// <param name="spinCoterParams">旋涂涂膜机参数</param>
        private void Draw(ObservableCollection<SpinCoterParam> spinCoterParams)
        {
            segments.Clear();
            var result = VariableList
     .Where(p => p.Time != 0 && p.Speed != 0 && p.Acc != 0)
     .ToList();
            if (result.Count == 0) return;
            foreach (var spincotePara in result)
            {
                segments.Add(new MotionSegment
                {
                    TargetVelocity = (double)spincotePara.Speed,
                    Time = (double)spincotePara.Time,
                    Acceleration = (double)spincotePara.Acc,
                    IsAcceleration = true
                });
            }
            CalculateSegmentTimings();
            DrawChart();
        }


        /// <summary>
        /// 计算段分组时序
        /// </summary>
        private void CalculateSegmentTimings()
        {
            double currentTime = 0;
            double currentVelocity = 0;

            foreach (var segment in segments)
            {
                segment.StartTime = currentTime;
                segment.StartVelocity = currentVelocity;

                // 计算加速/减速阶段所需时间
                double accelerationTime;
                if (segment.IsAcceleration)
                {
                    // 加速阶段
                    accelerationTime = (segment.TargetVelocity - currentVelocity) / segment.Acceleration;
                    segment.EndVelocity = segment.TargetVelocity;
                }
                else
                {
                    // 减速阶段
                    accelerationTime = (currentVelocity - segment.TargetVelocity) / segment.Acceleration;
                    segment.EndVelocity = segment.TargetVelocity;
                }

                // 计算结束时间
                segment.EndTime = currentTime + accelerationTime + segment.Time;

                // 更新当前时间和速度
                currentTime = segment.EndTime;
                currentVelocity = segment.EndVelocity;
            }
        }

        /// <summary>
        /// 图表画布大小已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (segments.Count > 0)
                DrawChart();
        }

        /// <summary>
        /// 绘制图表
        /// </summary>
        private void DrawChart()
        {
            chartCanvas.Children.Clear();

            if (chartCanvas.ActualWidth < 100 || chartCanvas.ActualHeight < 100)
                return;

            // 计算总时间和最大速度
            double totalTime = segments.Sum(p => p.Time);
            double maxVelocity = 0;

            foreach (var segment in segments)
            {
                maxVelocity = Math.Max(maxVelocity, segment.TargetVelocity);
                maxVelocity = Math.Max(maxVelocity, segment.StartVelocity);
                maxVelocity = Math.Max(maxVelocity, segment.EndVelocity);
            }

            // 添加10%的余量
            maxVelocity *= 1.1;
            totalTime *= 1.05;

            // 设置边距和刻度
            double margin = 50;
            double chartWidth = chartCanvas.ActualWidth - 2 * margin;
            double chartHeight = chartCanvas.ActualHeight - 2 * margin;

            // 绘制坐标轴
            DrawAxes(margin, chartWidth, chartHeight);

            // 绘制网格线
            DrawGridLines(margin, chartWidth, chartHeight, totalTime, maxVelocity);

            // 绘制曲线
            DrawVelocityCurve(margin, chartWidth, chartHeight, totalTime, maxVelocity);

            // 添加标题和标签
            AddLabels(margin, chartWidth, chartHeight);

            // 添加数据点标记
            AddDataPointMarkers(margin, chartWidth, chartHeight, totalTime, maxVelocity);
        }

        /// <summary>
        /// 绘制轴
        /// </summary>
        /// <param name="margin">边距</param>
        /// <param name="chartWidth">图表宽度</param>
        /// <param name="chartHeight">图表高度</param>
        private void DrawAxes(double margin, double chartWidth, double chartHeight)
        {
            // X轴 (时间轴)
            Line xAxis = new Line
            {
                X1 = margin,
                Y1 = margin + chartHeight,
                X2 = margin + chartWidth,
                Y2 = margin + chartHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            chartCanvas.Children.Add(xAxis);

            // Y轴 (速度轴)
            Line yAxis = new Line
            {
                X1 = margin,
                Y1 = margin,
                X2 = margin,
                Y2 = margin + chartHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            chartCanvas.Children.Add(yAxis);

            // 添加箭头
            DrawArrow(margin + chartWidth, margin + chartHeight, margin + chartWidth + 10, margin + chartHeight); // X轴箭头
            DrawArrow(margin, margin, margin, margin - 10); // Y轴箭头
        }

        /// <summary>
        /// 绘制箭头
        /// </summary>
        /// <param name="x1">横向1</param>
        /// <param name="y1">纵向1</param>
        /// <param name="x2">横向2</param>
        /// <param name="y2">纵向2</param>
        private void DrawArrow(double x1, double y1, double x2, double y2)
        {
            Line arrow = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            chartCanvas.Children.Add(arrow);
        }

        /// <summary>
        /// 绘制网格行
        /// </summary>
        /// <param name="margin">边距</param>
        /// <param name="chartWidth">图表宽度</param>
        /// <param name="chartHeight">图表高度</param>
        /// <param name="totalTime">总计时间</param>
        /// <param name="maxVelocity">最大速度</param>
        private void DrawGridLines(double margin, double chartWidth, double chartHeight, double totalTime, double maxVelocity)
        {
            // 水平网格线 (速度)
            for (int i = 1; i <= 5; i++)
            {
                double y = margin + chartHeight - (i * chartHeight / 5);

                Line gridLine = new Line
                {
                    X1 = margin,
                    Y1 = y,
                    X2 = margin + chartWidth,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                };
                chartCanvas.Children.Add(gridLine);

                // 添加刻度标签
                TextBlock label = new TextBlock
                {
                    Text = (i * maxVelocity / 5).ToString("0"),
                    Foreground = Brushes.Black
                };
                Canvas.SetLeft(label, margin - 35);
                Canvas.SetTop(label, y - 8);
                chartCanvas.Children.Add(label);
            }

            // 垂直网格线 (时间)
            for (int i = 1; i <= 10; i++)
            {
                double x = margin + (i * chartWidth / 10);

                Line gridLine = new Line
                {
                    X1 = x,
                    Y1 = margin,
                    X2 = x,
                    Y2 = margin + chartHeight,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                };
                chartCanvas.Children.Add(gridLine);

                // 添加刻度标签
                TextBlock label = new TextBlock
                {
                    Text = (i * totalTime / 10).ToString("0.0"),
                    Foreground = Brushes.Black
                };
                Canvas.SetLeft(label, x - 10);
                Canvas.SetTop(label, margin + chartHeight + 5);
                chartCanvas.Children.Add(label);
            }
        }

        /// <summary>
        /// 绘制速度曲线
        /// </summary>
        /// <param name="margin">边距</param>
        /// <param name="chartWidth">图表宽度</param>
        /// <param name="chartHeight">图表高度</param>
        /// <param name="totalTime">总计时间</param>
        /// <param name="maxVelocity">最大速度</param>
        private void DrawVelocityCurve(double margin, double chartWidth, double chartHeight, double totalTime, double maxVelocity)
        {
            Polyline curve = new Polyline
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2
            };

            // 添加起点 (0,0)
            curve.Points.Add(new Point(margin, margin + chartHeight));

            // 遍历所有段，计算曲线上的点
            foreach (var segment in segments)
            {
                // 计算加速/减速阶段的点
                double accelerationTime;
                if (segment.IsAcceleration)
                {
                    accelerationTime = (segment.TargetVelocity - segment.StartVelocity) / segment.Acceleration;
                }
                else
                {
                    accelerationTime = (segment.StartVelocity - segment.TargetVelocity) / segment.Acceleration;
                }

                // 绘制加速/减速阶段
                int pointsCount = 50;
                for (int i = 0; i <= pointsCount; i++)
                {
                    double t = (double)i / pointsCount * accelerationTime;
                    double velocity;

                    if (segment.IsAcceleration)
                    {
                        velocity = segment.StartVelocity + segment.Acceleration * t;
                    }
                    else
                    {
                        velocity = segment.StartVelocity - segment.Acceleration * t;
                    }

                    double x = margin + ((segment.StartTime + t) / totalTime) * chartWidth;
                    double y = margin + chartHeight - (velocity / maxVelocity) * chartHeight;

                    curve.Points.Add(new Point(x, y));
                }

                // 绘制匀速阶段
                pointsCount = 20;
                for (int i = 1; i <= pointsCount; i++)
                {
                    double t = (double)i / pointsCount * segment.Time;
                    double velocity = segment.TargetVelocity;

                    double x = margin + ((segment.StartTime + accelerationTime + t) / totalTime) * chartWidth;
                    double y = margin + chartHeight - (velocity / maxVelocity) * chartHeight;

                    curve.Points.Add(new Point(x, y));
                }
            }

            chartCanvas.Children.Add(curve);
        }

        /// <summary>
        /// 添加数据点标记
        /// </summary>
        /// <param name="margin">边距</param>
        /// <param name="chartWidth">图表宽度</param>
        /// <param name="chartHeight">图表高度</param>
        /// <param name="totalTime">总计时间</param>
        /// <param name="maxVelocity">最大速度</param>
        private void AddDataPointMarkers(double margin, double chartWidth, double chartHeight, double totalTime, double maxVelocity)
        {
            int segmentIndex = 1;

            foreach (var segment in segments)
            {
                Brush color = segmentIndex == 1 ? Brushes.Red :
                             segmentIndex == 2 ? Brushes.Green :
                             segmentIndex == 3 ? Brushes.Purple : Brushes.Orange;

                // 标记起点
                DrawPointMarker(
                    margin + (segment.StartTime / totalTime) * chartWidth,
                    margin + chartHeight - (segment.StartVelocity / maxVelocity) * chartHeight,
                    color,
                    $"段{segmentIndex}起点: {segment.StartVelocity:F0}"
                );

                // 标记终点
                DrawPointMarker(
                    margin + (segment.EndTime / totalTime) * chartWidth,
                    margin + chartHeight - (segment.EndVelocity / maxVelocity) * chartHeight,
                    color,
                    $"段{segmentIndex}终点: {segment.EndVelocity:F0}"
                );

                // 标记目标速度点（如果与终点不同）
                if (Math.Abs(segment.TargetVelocity - segment.EndVelocity) > 0.1)
                {
                    // 计算达到目标速度的时间
                    double accelerationTime;
                    if (segment.IsAcceleration)
                    {
                        accelerationTime = (segment.TargetVelocity - segment.StartVelocity) / segment.Acceleration;
                    }
                    else
                    {
                        accelerationTime = (segment.StartVelocity - segment.TargetVelocity) / segment.Acceleration;
                    }

                    DrawPointMarker(
                        margin + ((segment.StartTime + accelerationTime) / totalTime) * chartWidth,
                        margin + chartHeight - (segment.TargetVelocity / maxVelocity) * chartHeight,
                        color,
                        $"段{segmentIndex}目标: {segment.TargetVelocity:F0}"
                    );
                }

                segmentIndex++;
            }
        }

        /// <summary>
        /// 绘制点标记
        /// </summary>
        /// <param name="x">横向</param>
        /// <param name="y">纵向</param>
        /// <param name="color">颜色</param>
        /// <param name="label">标签</param>
        private void DrawPointMarker(double x, double y, Brush color, string label)
        {
            Ellipse marker = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = color,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            Canvas.SetLeft(marker, x - 4);
            Canvas.SetTop(marker, y - 4);
            chartCanvas.Children.Add(marker);

            TextBlock text = new TextBlock
            {
                Text = label,
                Foreground = Brushes.Black,
                FontSize = 10,
                Background = Brushes.White,
                Padding = new Thickness(2)
            };
            Canvas.SetLeft(text, x + 5);
            Canvas.SetTop(text, y - 10);
            chartCanvas.Children.Add(text);
        }

        /// <summary>
        /// 添加标签
        /// </summary>
        /// <param name="margin">边距</param>
        /// <param name="chartWidth">图表宽度</param>
        /// <param name="chartHeight">图表高度</param>
        private void AddLabels(double margin, double chartWidth, double chartHeight)
        {
            // X轴标签 (时间)
            TextBlock xLabel = new TextBlock
            {
                Text = "Time (Sec)",
                FontSize = 8,
                FontWeight = FontWeights.Bold
            };
            Canvas.SetLeft(xLabel, margin + chartWidth / 2 - 30);
            Canvas.SetTop(xLabel, margin + chartHeight + 25);
            chartCanvas.Children.Add(xLabel);

            // Y轴标签 (速度)
            TextBlock yLabel = new TextBlock
            {
                Text = "Velocity",
                FontSize = 8,
                FontWeight = FontWeights.Bold,
                RenderTransform = new RotateTransform(-90)
            };
            Canvas.SetLeft(yLabel, 2);
            Canvas.SetTop(yLabel, margin + chartHeight / 2 - 30);
            chartCanvas.Children.Add(yLabel);

            // 图表标题
            TextBlock title = new TextBlock
            {
                Text = "Velocity-Time",
                FontSize = 15,
                FontWeight = FontWeights.Bold
            };
            Canvas.SetLeft(title, margin + chartWidth / 2 - 60);
            Canvas.SetTop(title, 5);
            chartCanvas.Children.Add(title);
        }

    }
}
