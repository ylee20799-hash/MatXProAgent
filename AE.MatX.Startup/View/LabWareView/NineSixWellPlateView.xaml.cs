using System.Windows;
using System.Windows.Input;
using WindowBusiness.Model;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using WindowBusiness.Model.LabWareModel;

namespace AE.MatX.Startup.View.LabWareView
{
    /*****************************************************************************
    ///类名称:    NineSixWellPlateView
    ///功能描述:  NineSixWellPlateView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// NineSixWellPlateView.xaml 的交互逻辑
    /// </summary>
    public partial class NineSixWellPlateView : UserControl
    {
        /// <summary>
        /// 初始化九六孔位孔板视图的新实例
        /// </summary>
        public NineSixWellPlateView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 获取或设置鼠标左侧按下命令
        /// </summary>
        public ICommand MouseLeftDownCommand
        {
            get => (ICommand)GetValue(MouseLeftDownCommandProperty);
            set => SetValue(MouseLeftDownCommandProperty, value);
        }

        /// <summary>
        /// 保存鼠标左侧按下命令属性
        /// </summary>
        public static readonly DependencyProperty MouseLeftDownCommandProperty =
           DependencyProperty.Register(
               "MouseLeftDownCommand",
               typeof(ICommand),
               typeof(NineSixWellPlateView));
        /// <summary>
        /// 获取或设置鼠标右侧按下命令
        /// </summary>
        public ICommand MouseRightDownCommand
        {
            get => (ICommand)GetValue(MouseRightDownCommandProperty);
            set => SetValue(MouseRightDownCommandProperty, value);
        }

        /// <summary>
        /// 保存鼠标右侧按下命令属性
        /// </summary>
        public static readonly DependencyProperty MouseRightDownCommandProperty =
           DependencyProperty.Register(
               "MouseRightDownCommand",
               typeof(ICommand),
               typeof(NineSixWellPlateView));

        /// <summary>
        /// 保存孔位属性
        /// </summary>
        public static readonly DependencyProperty WellsProperty =
    DependencyProperty.Register(
        nameof(Wells),
        typeof(ObservableCollection<WellPlateModel>),
        typeof(NineSixWellPlateView),
        new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置孔位
        /// </summary>
        public ObservableCollection<WellPlateModel> Wells
        {
            get => (ObservableCollection<WellPlateModel>)GetValue(WellsProperty);
            set => SetValue(WellsProperty, value);
        }

    }
}
