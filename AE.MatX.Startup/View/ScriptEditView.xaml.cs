using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    ScriptEditView
    ///功能描述:  ScriptEditView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// ScriptEditView.xaml 的交互逻辑
    /// </summary>
    public partial class ScriptEditView : UserControl
    {
        /// <summary>
        /// 初始化脚本编辑视图的新实例
        /// </summary>
        public ScriptEditView()
        {
            InitializeComponent();
            //DataContext = new VariableManageViewModel();
        }
        /// <summary>
        /// 按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var treeview = this.CustomTreeView;
        }

        /// <summary>
        /// 滚动查看器预览鼠标滚轮
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scrollViewer = (ScrollViewer)sender;
            scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - e.Delta);
            e.Handled = true;
        }
    }
}
