using System.Windows;
using System.Windows.Controls;
using AE.MatX.Startup.ViewModel;
using System.Windows.Media.Imaging;
using System.Windows.Controls.Primitives;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    LoginView
    ///功能描述:  LoginView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    public partial class LoginView : UserControl
    {
        /// <summary>
        /// 初始化登录视图的新实例
        /// </summary>
        public LoginView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 切换按钮响应点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ToggleButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                if (toggleButton.IsChecked == true)
                {
                    TextBoxPassword.Visibility = Visibility.Visible;
                    PasswordBoxPassword.Visibility = Visibility.Collapsed;
                    EyeIcon.Source = new BitmapImage(new Uri("/Resources/Images/visible.png", UriKind.Relative));
                }
                else
                {
                    TextBoxPassword.Visibility = Visibility.Collapsed;
                    PasswordBoxPassword.Visibility = Visibility.Visible;
                    EyeIcon.Source = new BitmapImage(new Uri("/Resources/Images/Invisible.png", UriKind.Relative));
                }
            }
        }

        /// <summary>
        /// 密码框密码响应密码已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void PasswordBoxPassword_OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is LoginViewModel loginViewModel)
            {
                loginViewModel.Password = PasswordBoxPassword.Password;
                loginViewModel.PlainPassword = PasswordBoxPassword.Password;
            }
        }

        /// <summary>
        /// 文本框密码响应文本已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TextBoxPassword_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is LoginViewModel loginViewModel)
            {
                loginViewModel.Password = TextBoxPassword.Text;
                loginViewModel.PlainPassword = TextBoxPassword.Text;
                PasswordBoxPassword.Password = TextBoxPassword.Text;
            }
        }
    }
}
