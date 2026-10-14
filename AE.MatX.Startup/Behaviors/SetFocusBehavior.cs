using System.Windows;
using HandyControl.Interactivity;

namespace AE.MatX.Startup.Behaviors
{
    /*****************************************************************************
    ///类名称:    SetFocusBehavior
    ///功能描述:  封装设置焦点行为的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设置焦点行为的数据及相关操作
    /// </summary>
    public class SetFocusBehavior : Behavior<UIElement>
    {

        #region 属性

        /// <summary>
        /// 保存是否需要焦点属性
        /// </summary>
        public static readonly DependencyProperty ShouldFocusProperty =
            DependencyProperty.Register(
                nameof(ShouldFocus),
                typeof(bool),
                typeof(SetFocusBehavior),
                new PropertyMetadata(false, OnShouldFocusChanged));

        /// <summary>
        /// 获取或设置是否需要焦点
        /// </summary>
        public bool ShouldFocus
        {
            get => (bool)GetValue(ShouldFocusProperty);
            set => SetValue(ShouldFocusProperty, value);
        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 处理是否需要焦点已变更事件
        /// </summary>
        /// <param name="d">数据</param>
        /// <param name="e">事件的附加数据</param>
        private static void OnShouldFocusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SetFocusBehavior behavior && behavior.AssociatedObject != null && (bool)e.NewValue)
            {
                behavior.AssociatedObject.Focus();
            }
        }

        #endregion

    }
}
