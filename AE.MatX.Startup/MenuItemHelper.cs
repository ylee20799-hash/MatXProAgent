using System.Windows;
using System.Windows.Controls;

namespace AE.MatX.Startup
{
    /*****************************************************************************
    ///类名称:    MenuItemHelper
    ///功能描述:  提供菜单项辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供菜单项辅助工具的辅助操作
    /// </summary>
    public static class MenuItemHelper
    {

        /// <summary>
        /// 保存是否选中属性
        /// </summary>
        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.RegisterAttached(
                "IsSelected",
                typeof(bool),
                typeof(MenuItemHelper),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// 获取是否选中
        /// </summary>
        /// <param name="item">项</param>
        public static bool GetIsSelected(MenuItem item) => (bool)item.GetValue(IsSelectedProperty);
        /// <summary>
        /// 设置是否选中
        /// </summary>
        /// <param name="item">项</param>
        /// <param name="value">值</param>
        public static void SetIsSelected(MenuItem item, bool value) => item.SetValue(IsSelectedProperty, value);

    }
}
