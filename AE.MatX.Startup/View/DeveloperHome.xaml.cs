using Dm;
using System.Windows;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Controls;
using Infragistics.Controls.Primitives;

namespace AE.MatX.Startup.View
{
/*****************************************************************************
///类名称:    DeveloperHome
///功能描述:  DeveloperHome.xaml 的交互逻辑
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/
    /// <summary>
    /// DeveloperHome.xaml 的交互逻辑
    /// </summary>
  
public partial class DeveloperHome : UserControl
    {
        /// <summary>
        /// 初始化开发人员回原点的新实例
        /// </summary>
        public DeveloperHome()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 菜单项点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_Click(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Parameter is string parameter)
            {
                ContentArea.Content = parameter;
            }
        }

        /// <summary>
        /// 菜单项用户点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItemUser_Click(object sender, RoutedEventArgs e)
        {
            if (MenuItemDevice.IsChecked)
            {
                MenuItemDevice.IsChecked = false;
                MenuItemUser.IsChecked = true;
            }
            else
            {
                MenuItemUser.IsChecked = true;
            }
        }

        /// <summary>
        /// 菜单项设备点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItemDevice_Click(object sender, RoutedEventArgs e)
        {
            if (MenuItemUser.IsChecked)
            {
                MenuItemUser.IsChecked = false;
                MenuItemDevice.IsChecked = true;
            }
            else
            {
                MenuItemDevice.IsChecked = true;
            }
        }

    }
}
