using AE.MatX.Model;
using System.Windows;
using Microsoft.Win32;
using AE.MatX.Startup.View;
using WindowBusiness.Model;
using System.Windows.Controls;
using AE.MatX.Startup.View.PersonalCenterView;

namespace AE.MatX.Startup.VIewModel
{
    /*****************************************************************************
    ///类名称:    WelcomeScreenView
    ///功能描述:  WelcomeScreenViewModel.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// WelcomeScreenViewModel.xaml 的交互逻辑
    /// </summary>
    public partial class WelcomeScreenView : UserControl
    {
        /// <summary>
        /// 保存脚本文件扩展
        /// </summary>
        private const string ScriptFileExtension = "matx";
        /// <summary>
        /// 初始化欢迎屏幕视图的新实例
        /// </summary>
        public WelcomeScreenView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 按钮基类响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        {
            //NewScript newScript = new NewScript();
            //bool? dialog = newScript.ShowDialog();
            //if (dialog == true)
            //{
            //    DelegateCenterUI.IsShowScript?.Invoke(true);
            //}
            DelegateCenter.ScriptNew?.Invoke();
        }

        /// <summary>
        /// 按钮基类打开点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonBase_OpenClick(object sender, RoutedEventArgs e)
        {
            //OpenScript newScript = new OpenScript();
            //bool? dialog = newScript.ShowDialog();
            //if (dialog == true)
            //{
            //    DelegateCenterUI.IsShowScript?.Invoke(true);
            //}

            DelegateCenter.ScriptOpen?.Invoke();
        }

        /// <summary>
        /// 按钮基类导入点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonBase_ImportClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = $"{ScriptFileExtension.ToUpper()} (*.{ScriptFileExtension})|*.{ScriptFileExtension}",
                Title = $"选择要导入的{ScriptFileExtension.ToUpper()}文件",
                DefaultExt = $".{ScriptFileExtension}",
                Multiselect = false,
                CheckFileExists = true,
                CheckPathExists = true
            };
            if (openFileDialog.ShowDialog() == true)
            {
                DeveloperHome developerHome = new DeveloperHome();
                DelegateCenterUI.ChangeContent(developerHome);
                DelegateCenterUI.ImportScript(openFileDialog.FileName);
            }

        }

        /// <summary>
        /// 菜单项响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent(UiCache.CacheContentSelect);
        }

        /// <summary>
        /// 菜单项输出点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_OutClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent(new LoginView());
        }

        /// <summary>
        /// 菜单项设置点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_SettingsClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent(new PersonalView());
        }
    }
}
