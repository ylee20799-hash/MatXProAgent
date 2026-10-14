using System.Windows;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet
{
    /*****************************************************************************
    ///类名称:    WaitAreaLocationView
    ///功能描述:  WaitAreaLocationView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// WaitAreaLocationView.xaml 的交互逻辑
    /// </summary>
    public partial class WaitAreaLocationView : UserControl
    {
        /// <summary>
        /// 初始化等待区域位置视图的新实例
        /// </summary>
        public WaitAreaLocationView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 当前选项卡控件响应大小已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MyTabControl_OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is TabControl tabControl)
            {
                foreach (var item in tabControl.Items)
                {
                    if (item is TabItem tabItem)
                    {
                        tabItem.Width = tabControl.ActualWidth / tabControl.Items.Count;
                    }
                }
            }
        }
    }
}
