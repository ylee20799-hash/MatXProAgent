using System.Windows;
using System.Diagnostics;
using WindowBusiness.Model;
using System.ComponentModel;
using System.Windows.Controls;
using System.Runtime.ExceptionServices;
using AE.MatX.Startup.View.PersonalCenterView;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    HomeWindow
    ///功能描述:  HomeWindow.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// HomeWindow.xaml 的交互逻辑
    /// </summary>
    public partial class HomeWindow : Window
    {
        /// <summary>
        /// 初始化回原点窗口的新实例
        /// </summary>
        public HomeWindow()
        {
            InitializeComponent();
            //MainContentControl.Content = new Frame()
            //{
            //    Content = new LoginView()
            //};
            DelegateCenterUI.ChangeContent = ChangeContent;
            DelegateCenterUI.ChangeContent(new LoginView());
        }
        /// <summary>
        /// 变更内容
        /// </summary>
        /// <param name="control">控件</param>
        private void ChangeContent(UserControl control)
        {
            try
            {
                Debug.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}-开始切换"+ control.GetType().FullName);
                Thread.Sleep(50);
                if (control is PersonalView)
                {
                    if (MainContentControl.Content is Frame frame)
                    {
                        UiCache.CacheContent = frame.Content as UserControl;
                    }
                }
                MainContentControl.Content = new Frame()
                {
                    Content = control
                };
                Debug.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}-切换完成" + control.GetType().FullName);
            }
            catch (OutOfMemoryException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        /// <summary>
        /// 回原点窗口响应关闭中
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void HomeWindow_OnClosing(object? sender, CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to exit?", "Question", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (DelegateCenterUI.CloseVerify != null)
                {
                    if (!DelegateCenterUI.CloseVerify.Invoke())
                    {
                        e.Cancel = true;
                    }
                }
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
