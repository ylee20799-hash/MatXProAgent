using System.Windows;
using WindowBusiness.Model;
using System.Windows.Controls;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    ModeSelectionView
    ///功能描述:  ModeSelectionView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// ModeSelectionView.xaml 的交互逻辑
    /// </summary>
    public partial class ModeSelectionView : UserControl
    {
        /// <summary>
        /// 初始化模式选择视图的新实例
        /// </summary>
        public ModeSelectionView()
        {
            InitializeComponent();
            Loaded += async (_, _) =>
            {
                if (DataContext is ViewModel.ModeSelectionViewModel model)
                    await model.InitializeAsync();
            };
        }

        /// <summary>
        /// 按钮基类智能调度点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonBase_AIClick(object sender, RoutedEventArgs e)
        {
            DelegateCenterUI.ChangeContent(new AIModelView());
        }

        /// <summary>
        /// 按钮基类开发人员点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ButtonBase_DeveloperClick(object sender, RoutedEventArgs e)
        {
            DeveloperHome developerHome = new DeveloperHome();
            DelegateCenterUI.ChangeContent(developerHome);
        }

        /// <summary>
        /// 模式选择视图响应已卸载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void ModeSelectionView_OnUnloaded(object sender, RoutedEventArgs e)
        {
            //ImageBackground.Source = null;
        }
    }
}
