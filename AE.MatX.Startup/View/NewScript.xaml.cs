using System.Windows;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    NewScript
    ///功能描述:  NewScript.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// NewScript.xaml 的交互逻辑
    /// </summary>
    public partial class NewScript : Window
    {
        /// <summary>
        /// 初始化新建脚本的新实例
        /// </summary>
        public NewScript()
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
            this.DialogResult = false;
            Close();
        }
    }
}
