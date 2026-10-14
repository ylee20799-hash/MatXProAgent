using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet
{
    /*****************************************************************************
    ///类名称:    PipettingView
    ///功能描述:  AddDataView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// AddDataView.xaml 的交互逻辑
    /// </summary>
    public partial class PipettingView : UserControl
    {
        /// <summary>
        /// 保存首项横向参数属性
        /// </summary>
        public static readonly DependencyProperty FirstXParameterProperty =
            DependencyProperty.Register(
                nameof(FirstXParameter),
                typeof(object),
                typeof(PipettingView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置首项横向参数
        /// </summary>
        public object FirstXParameter
        {
            get => (object)GetValue(FirstXParameterProperty);
            set => SetValue(FirstXParameterProperty, value);
        }
        /// <summary>
        /// 初始化移液视图的新实例
        /// </summary>
        public PipettingView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 用户控件鼠标按下
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Focus(); // 手动设置焦点
            Keyboard.Focus(this); // 确保键盘焦点也设置
            e.Handled = true; // 阻止事件继续传递
        }
    }
}
