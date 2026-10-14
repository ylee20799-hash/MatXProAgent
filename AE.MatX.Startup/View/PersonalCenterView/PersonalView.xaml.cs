using System.Windows;
using WindowBusiness.Model;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Controls.Primitives;

namespace AE.MatX.Startup.View.PersonalCenterView
{
    /*****************************************************************************
    ///类名称:    PersonalView
    ///功能描述:  PersonalView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// PersonalView.xaml 的交互逻辑
    /// </summary>
    public partial class PersonalView : UserControl
    {
        /// <summary>
        /// 初始化个人视图的新实例
        /// </summary>
        public PersonalView()
        {
            InitializeComponent();
            BtnScript.IsChecked = true;
            ShowPage("ScriptManagement");
            DelegateCenterUI.ChangePersonalContent = control =>
            {
                Thread.Sleep(50);
                ContentArea.Content = new Frame()
                {
                    Content = control
                };

            };
        }

        /// <summary>
        /// 处理导航点击事件
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void OnNavClick(object sender, RoutedEventArgs e)
        {
            var tag = ((Button)sender).Tag.ToString();
            ShowPage(tag);
        }

        /// <summary>
        /// 处理导航已勾选事件
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void OnNavChecked(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton tb) return;

            // 1. 先统一恢复所有图标为默认
            ImgScript.Source = new BitmapImage(new Uri("/Resources/Images/Script.png", UriKind.Relative));
            ImgPersonal.Source = new BitmapImage(new Uri("/Resources/Images/Personal.png", UriKind.Relative));
            ImgUser.Source = new BitmapImage(new Uri("/Resources/Images/User.png", UriKind.Relative));

            // 2. 根据当前选中项替换图标
            switch (tb.Tag.ToString())
            {
                case "ScriptManagement":
                    ImgScript.Source = new BitmapImage(new Uri("/Resources/Images/Script_Pressed.png", UriKind.Relative));
                    break;
                case "PersonalInformation":
                    ImgPersonal.Source = new BitmapImage(new Uri("/Resources/Images/Personal_Pressed.png", UriKind.Relative));
                    break;
                case "UserManagement":
                    ImgUser.Source = new BitmapImage(new Uri("/Resources/Images/User_Pressed.png", UriKind.Relative));
                    break;
            }
            ShowPage(tb.Tag.ToString());
        }


        /// <summary>
        /// 显示页面
        /// </summary>
        /// <param name="pageKey">页面键</param>
        private void ShowPage(string pageKey)
        {
            switch (pageKey)
            {
                case "ScriptManagement":
                    ContentArea.Content = new ScriptManagementView();
                    break;
                case "PersonalInformation":
                    ContentArea.Content = new PersonalInformationView();
                    break;
                case "UserManagement":
                    ContentArea.Content = new UserManagementView();
                    break;
            }
        }

        /// <summary>
        /// 菜单项响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent?.Invoke(UiCache.CacheContent);
        }
    }
}
