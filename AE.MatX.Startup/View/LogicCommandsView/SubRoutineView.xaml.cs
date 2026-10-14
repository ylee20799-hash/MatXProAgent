using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.LogicCommandsView
{
    /*****************************************************************************
    ///类名称:    SubRoutineView
    ///功能描述:  SubRoutineView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// SubRoutineView.xaml 的交互逻辑
    /// </summary>
    public partial class SubRoutineView : UserControl
    {
        /// <summary>
        /// 初始化子项程序视图的新实例
        /// </summary>
        public SubRoutineView()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 获取或设置拖拽边框
        /// </summary>
        public Border DragBorder
        {
            get { return DragBor; }
        }
        /// <summary>
        /// 用户控件鼠标按下
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void UserControl_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Focus(); // 手动设置焦点
            Keyboard.Focus(this); // 确保键盘焦点也设置
            e.Handled = true; // 阻止事件继续传递
        }
    }
}
