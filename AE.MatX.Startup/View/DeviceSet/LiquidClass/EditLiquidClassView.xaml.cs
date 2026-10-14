using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet.LiquidClass
{
    /*****************************************************************************
    ///类名称:    EditLiquidClassView
    ///功能描述:  EditLiquidClassView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// EditLiquidClassView.xaml 的交互逻辑
    /// </summary>
    public partial class EditLiquidClassView : UserControl
    {
        /// <summary>
        /// 初始化编辑液体类别视图的新实例
        /// </summary>
        public EditLiquidClassView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 滚动查看器预览鼠标滚轮
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer scv = (ScrollViewer)sender;
            scv.ScrollToVerticalOffset(scv.VerticalOffset - e.Delta);
            e.Handled = true;
        }
    }
}
