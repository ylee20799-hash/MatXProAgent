using System.IO;
using System.Windows;
using HelixToolkit.Wpf;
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
    ///类名称:    Joint
    ///功能描述:  封装关节的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装关节的数据及相关操作
    /// </summary>
    class Joint
    {
        /// <summary>
        /// 保存模型
        /// </summary>
        public Model3D model = null;
        /// <summary>
        /// 保存角度
        /// </summary>
        public double angle = 0;
        /// <summary>
        /// 保存角度最小
        /// </summary>
        public double angleMin = -180;
        /// <summary>
        /// 保存角度最大
        /// </summary>
        public double angleMax = 180;
        /// <summary>
        /// 保存旋转点横向
        /// </summary>
        public int rotPointX = 0;
        /// <summary>
        /// 保存旋转点纵向
        /// </summary>
        public int rotPointY = 0;
        /// <summary>
        /// 保存旋转点垂直方向
        /// </summary>
        public int rotPointZ = 0;
        /// <summary>
        /// 保存旋转轴横向
        /// </summary>
        public int rotAxisX = 0;
        /// <summary>
        /// 保存旋转轴纵向
        /// </summary>
        public int rotAxisY = 0;
        /// <summary>
        /// 保存旋转轴垂直方向
        /// </summary>
        public int rotAxisZ = 0;

        /// <summary>
        /// 初始化关节的新实例
        /// </summary>
        /// <param name="pModel">参数模型</param>
        public Joint(Model3D pModel)
        {
            model = pModel;
        }
    }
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
        /// 保存旋转角度
        /// </summary>
        Model3DGroup RA = new Model3DGroup();
        /// <summary>
        /// 保存几何模型
        /// </summary>
        Model3D geom = null;
        /// <summary>
        /// 保存关节
        /// </summary>
        List<Joint> joints = null;

        /// <summary>
        /// 保存切换关节
        /// </summary>
        bool switchingJoint = false;
        /// <summary>
        /// 保存是否动画播放
        /// </summary>
        bool isAnimating = false;

        /// <summary>
        /// 保存原有颜色
        /// </summary>
        Color oldColor = Colors.White;
        /// <summary>
        /// 保存原有选中模型
        /// </summary>
        GeometryModel3D oldSelectedModel = null;
        /// <summary>
        /// 保存基类路径
        /// </summary>
        string basePath = "";
        /// <summary>
        /// 保存可视化
        /// </summary>
        ModelVisual3D visual;
        /// <summary>
        /// 保存采样距离
        /// </summary>
        double SamplingDistance = 0.15;
        /// <summary>
        /// 保存距离阈值
        /// </summary>
        double DistanceThreshold = 20;

        //为模型对象提供渲染
        /// <summary>
        /// 保存机械臂机械臂
        /// </summary>
        ModelVisual3D RoboticArm = new ModelVisual3D();
        /// <summary>
        /// 保存系数1
        /// </summary>
        Transform3DGroup F1;
        /// <summary>
        /// 保存系数2
        /// </summary>
        Transform3DGroup F2;
        /// <summary>
        /// 保存系数3
        /// </summary>
        Transform3DGroup F3;
        /// <summary>
        /// 保存系数4
        /// </summary>
        Transform3DGroup F4;
        /// <summary>
        /// 保存半径
        /// </summary>
        RotateTransform3D R;
        /// <summary>
        /// 保存对象
        /// </summary>
        TranslateTransform3D T;

        //所有 stl 文件的目录
        /// <summary>
        /// 保存模型路径1
        /// </summary>
        private const string MODEL_PATH1 = "WorkTable2.stl";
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
            //basePath = Path.Combine(Directory.GetCurrentDirectory(), "3D_Models");
            //List<string> modelsNames = new List<string>();
            //modelsNames.Add(MODEL_PATH1);
            //RoboticArm.Content = Initialize_Environment(modelsNames);
            //R = new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1, 0, 0),
            //   90), new Point3D(0, 0, 0));
            //joints[0].model.Transform = R;
            //viewPort3d.Children.Add(RoboticArm);
            viewPort3d.Camera.LookDirection = new Vector3D(-23.324, 5422.413, -10962.841);
            viewPort3d.Camera.UpDirection = new Vector3D(-0.002, 0.147, 0.99);
            viewPort3d.Camera.Position = new Point3D(781.475, -1374.693, 2775.332);
        }

     

        /// <summary>
        /// 初始化环境
        /// </summary>
        /// <param name="modelsNames">模型名称</param>
        private Model3DGroup Initialize_Environment(List<string> modelsNames)
        {
            try
            {
                ModelImporter import = new ModelImporter();
                joints = new List<Joint>();
                foreach (string modelName in modelsNames)
                {
                    var materialGroup = new MaterialGroup();
                    Color mainColor = Colors.White;
                    EmissiveMaterial emissMat = new EmissiveMaterial(new SolidColorBrush(mainColor));
                    DiffuseMaterial diffMat = new DiffuseMaterial(new SolidColorBrush(mainColor));
                    SpecularMaterial specMat = new SpecularMaterial(new SolidColorBrush(mainColor), 200);
                    materialGroup.Children.Add(emissMat);
                    materialGroup.Children.Add(diffMat);
                    materialGroup.Children.Add(specMat);
                    string fullName = Path.Combine(basePath, modelName);
                    Model3DGroup link = null;
                    GeometryModel3D model = null;
                    link = import.Load(fullName);
                    model = link.Children[0] as GeometryModel3D;
                    model.Material = materialGroup;
                    model.BackMaterial = materialGroup;
                    joints.Add(new Joint(link));
                }
                RA.Children.Add(joints[0].model);
                Color cableColor = Colors.Gray;
                changeModelColor(joints[0], cableColor);
            }
            catch (Exception e)
            {
                MessageBox.Show("Exception Error:" + e.StackTrace);
            }
            return RA;
        }

        /// <summary>
        /// 变更模型颜色
        /// </summary>
        /// <param name="pJoint">参数关节</param>
        /// <param name="newColor">新建颜色</param>
        private Color changeModelColor(Joint pJoint, Color newColor)
        {
            Model3DGroup models = ((Model3DGroup)pJoint.model);
            return changeModelColor(models.Children[0] as GeometryModel3D, newColor);
        }

        /// <summary>
        /// 变更模型颜色
        /// </summary>
        /// <param name="pModel">参数模型</param>
        /// <param name="newColor">新建颜色</param>
        private Color changeModelColor(GeometryModel3D pModel, Color newColor)
        {
            if (pModel == null)
                return oldColor;
            Color previousColor = Colors.Black;
            MaterialGroup mg = (MaterialGroup)pModel.Material;
            if (mg.Children.Count > 0)
            {
                try
                {
                    previousColor = ((EmissiveMaterial)mg.Children[0]).Color;
                    ((EmissiveMaterial)mg.Children[0]).Color = newColor;
                    ((DiffuseMaterial)mg.Children[1]).Color = newColor;
                }
                catch (Exception exc)
                {
                    previousColor = oldColor;
                }
            }
            return previousColor;
        }

        /// <summary>
        /// 3数据工作台视图响应已卸载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void _3DWorktableView_OnUnloaded(object sender, RoutedEventArgs e)
        {
            //viewPort3d.Children.Remove(RoboticArm);
            //if (RoboticArm != null)
            //{
            //    var modelGroup = RoboticArm.Content as Model3DGroup;
            //    modelGroup?.Children.Clear();
            //    RoboticArm.Content = null;
            //}
            //R = null;
            //joints.Clear();
            //this.Dispose();
            //GC.Collect();
            //GC.WaitForPendingFinalizers();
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
                    RoboticArm = null;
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
        /// 鼠标进入左侧面板时显示滑出面板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LeftPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            if (!_isPanelOpen)
            {
                ShowSlidePanel();
            }
        }

        /// <summary>
        /// 将可拖拽的容器注册鼠标按下事件，以在拖动开始时隐藏滑出面板
        /// </summary>
        private void InitializeDragEvents()
        {
            var draggableContainers = new[]
            {
                NinetySixWell,
                SixWell,
                TwelveWell,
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

            LeftPanel.BeginAnimation(Canvas.LeftProperty, animation);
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

            LeftPanel.BeginAnimation(Canvas.LeftProperty, animation);
        }
    }
}
