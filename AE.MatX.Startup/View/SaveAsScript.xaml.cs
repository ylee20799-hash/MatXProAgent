using System.Windows;

namespace AE.MatX.Startup.View
{
    /*****************************************************************************
    ///类名称:    SaveAsScript
    ///功能描述:  封装保存作为脚本的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装保存作为脚本的数据及相关操作
    /// </summary>
    public partial class SaveAsScript : Window
    {
        /// <summary>
        /// 初始化保存作为脚本的新实例
        /// </summary>
        public SaveAsScript()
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
            DialogResult = false;
            Close();
        }
    }
}
