using System.Windows;
using System.Windows.Input;
using AE.MatX.Common.Helper;
using AE.MatX.WpfLibrary.MessageBoxExt;

namespace AE.MatX.Startup;
/*****************************************************************************
///类名称:    MainWindow
///功能描述:  Interaction logic for MainWindow.xaml
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// 初始化主流程窗口的新实例
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

    }

    /// <summary>
    /// 按钮点击
    /// </summary>
    /// <param name="sender">触发事件的对象</param>
    /// <param name="e">事件的附加数据</param>
    private void Button_Click(object sender, RoutedEventArgs e)
    {
        CustomMessageBox.Show("用户名或密码错误!", CustomMessageBoxButton.OKCancel, CustomMessageBoxIcon.Success);
        MyLogHelper.Info("hello world");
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
