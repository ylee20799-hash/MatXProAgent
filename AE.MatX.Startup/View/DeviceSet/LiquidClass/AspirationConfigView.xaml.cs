using System.Windows;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet.LiquidClass
{
    /*****************************************************************************
    ///类名称:    AspirationConfigView
    ///功能描述:  AspirationConfigView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// AspirationConfigView.xaml 的交互逻辑
    /// </summary>
    public partial class AspirationConfigView : UserControl
    {
        /// <summary>
        /// 初始化吸液配置视图的新实例
        /// </summary>
        public AspirationConfigView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 保存吸液速度属性
        /// </summary>
        public static readonly DependencyProperty AspirationSpeedProperty =
    DependencyProperty.Register(nameof(AspirationSpeed), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置吸液速度
        /// </summary>
        public int AspirationSpeed
        {
            get => (int)GetValue(AspirationSpeedProperty);
            set => SetValue(AspirationSpeedProperty, value);
        }

        /// <summary>
        /// 保存延时属性
        /// </summary>
        public static readonly DependencyProperty DelayProperty =
            DependencyProperty.Register(nameof(Delay), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置延时
        /// </summary>
        public int Delay
        {
            get => (int)GetValue(DelayProperty);
            set => SetValue(DelayProperty, value);
        }

        /// <summary>
        /// 保存多余体积属性
        /// </summary>
        public static readonly DependencyProperty ExcessVolumeProperty =
            DependencyProperty.Register(nameof(ExcessVolume), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置多余体积
        /// </summary>
        public int ExcessVolume
        {
            get => (int)GetValue(ExcessVolumeProperty);
            set => SetValue(ExcessVolumeProperty, value);
        }

        /// <summary>
        /// 保存前导空气间隙属性
        /// </summary>
        public static readonly DependencyProperty LeadingAirgapProperty =
            DependencyProperty.Register(nameof(LeadingAirgap), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置前导空气间隙
        /// </summary>
        public int LeadingAirgap
        {
            get => (int)GetValue(LeadingAirgapProperty);
            set => SetValue(LeadingAirgapProperty, value);
        }

        /// <summary>
        /// 保存预处理体积属性
        /// </summary>
        public static readonly DependencyProperty ConditioningVolumeProperty =
            DependencyProperty.Register(nameof(ConditioningVolume), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置预处理体积
        /// </summary>
        public int ConditioningVolume
        {
            get => (int)GetValue(ConditioningVolumeProperty);
            set => SetValue(ConditioningVolumeProperty, value);
        }

        /// <summary>
        /// 保存尾部空气间隙属性
        /// </summary>
        public static readonly DependencyProperty TrailingAirgapProperty =
            DependencyProperty.Register(nameof(TrailingAirgap), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置尾部空气间隙
        /// </summary>
        public int TrailingAirgap
        {
            get => (int)GetValue(TrailingAirgapProperty);
            set => SetValue(TrailingAirgapProperty, value);
        }

        /// <summary>
        /// 保存回撤偏移量属性
        /// </summary>
        public static readonly DependencyProperty RetractOffsetProperty =
            DependencyProperty.Register(nameof(RetractOffset), typeof(double), typeof(AspirationConfigView), new PropertyMetadata(0.0));
        /// <summary>
        /// 获取或设置回撤偏移量
        /// </summary>
        public double RetractOffset
        {
            get => (double)GetValue(RetractOffsetProperty);
            set => SetValue(RetractOffsetProperty, value);
        }

        /// <summary>
        /// 保存是否液体等级检测属性
        /// </summary>
        public static readonly DependencyProperty IsLiquidLevelDetectionProperty =
            DependencyProperty.Register(nameof(IsLiquidLevelDetection), typeof(bool), typeof(AspirationConfigView), new PropertyMetadata(false));
        /// <summary>
        /// 获取或设置是否液体等级检测
        /// </summary>
        public bool IsLiquidLevelDetection
        {
            get => (bool)GetValue(IsLiquidLevelDetectionProperty);
            set => SetValue(IsLiquidLevelDetectionProperty, value);
        }

        /// <summary>
        /// 保存检测位置属性
        /// </summary>
        public static readonly DependencyProperty DetectionPositionProperty =
            DependencyProperty.Register(nameof(DetectionPosition), typeof(string), typeof(AspirationConfigView), new PropertyMetadata(string.Empty));
        /// <summary>
        /// 获取或设置检测位置
        /// </summary>
        public string DetectionPosition
        {
            get => (string)GetValue(DetectionPositionProperty);
            set => SetValue(DetectionPositionProperty, value);
        }

        /// <summary>
        /// 保存检测速度属性
        /// </summary>
        public static readonly DependencyProperty DetectionSpeedProperty =
            DependencyProperty.Register(nameof(DetectionSpeed), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置检测速度
        /// </summary>
        public int DetectionSpeed
        {
            get => (int)GetValue(DetectionSpeedProperty);
            set => SetValue(DetectionSpeedProperty, value);
        }

        /// <summary>
        /// 保存检测阈值属性
        /// </summary>
        public static readonly DependencyProperty DetectionThresholdProperty =
            DependencyProperty.Register(nameof(DetectionThreshold), typeof(int), typeof(AspirationConfigView), new PropertyMetadata(0));
        /// <summary>
        /// 获取或设置检测阈值
        /// </summary>
        public int DetectionThreshold
        {
            get => (int)GetValue(DetectionThresholdProperty);
            set => SetValue(DetectionThresholdProperty, value);
        }

    }
}
