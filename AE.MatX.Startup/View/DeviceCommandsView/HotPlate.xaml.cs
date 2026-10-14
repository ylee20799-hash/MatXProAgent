using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Navigation;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace AE.MatX.Startup.View.DeviceCommandsView
{
    /*****************************************************************************
    ///类名称:    HotPlate
    ///功能描述:  HotPlate.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// HotPlate.xaml 的交互逻辑
    /// </summary>
    public partial class HotPlate : UserControl
    {
        /// <summary>
        /// 初始化加热孔板的新实例
        /// </summary>
        public HotPlate()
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

        }
    }
}
