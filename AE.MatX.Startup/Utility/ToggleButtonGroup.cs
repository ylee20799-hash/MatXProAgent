using System.Windows;
using System.Windows.Controls.Primitives;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    ToggleButtonGroup
    ///功能描述:  封装切换按钮分组的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装切换按钮分组的数据及相关操作
    /// </summary>
    public static class ToggleButtonGroup
    {

        #region 附加属性 Name

        /// <summary>
        /// 保存名称属性
        /// </summary>
        public static readonly DependencyProperty NameProperty =
            DependencyProperty.RegisterAttached(
                "Name",
                typeof(string),
                typeof(ToggleButtonGroup),
                new PropertyMetadata(null, OnNameChanged));

        /// <summary>
        /// 获取名称
        /// </summary>
        /// <param name="element">元素</param>
        public static string GetName(ToggleButton element) =>
            (string)element.GetValue(NameProperty);

        /// <summary>
        /// 设置名称
        /// </summary>
        /// <param name="element">元素</param>
        /// <param name="value">值</param>
        public static void SetName(ToggleButton element, string value) =>
            element.SetValue(NameProperty, value);

        #endregion

        #region 内部管理

        /// <summary>
        /// 保存分组
        /// </summary>
        private static readonly Dictionary<string, List<ToggleButton>> Groups =
            new Dictionary<string, List<ToggleButton>>();

        // 标记：是否正在批量设置 IsChecked，防止递归
        /// <summary>
        /// 保存是否更新中
        /// </summary>
        private static bool _isUpdating;

        /// <summary>
        /// 处理名称已变更事件
        /// </summary>
        /// <param name="d">数据</param>
        /// <param name="e">事件的附加数据</param>
        private static void OnNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not ToggleButton tb) return;

            // 从旧组移除
            if (e.OldValue is string oldGroup && Groups.TryGetValue(oldGroup, out var oldList))
                oldList.Remove(tb);

            // 加入新组
            if (e.NewValue is string newGroup)
            {
                if (!Groups.TryGetValue(newGroup, out var list))
                {
                    list = new List<ToggleButton>();
                    Groups[newGroup] = list;
                }
                list.Add(tb);

                // 只注册一次
                tb.Checked -= TbOnChecked;
                tb.Checked += TbOnChecked;
                tb.Unchecked -= TbOnUnchecked;
                tb.Unchecked += TbOnUnchecked;
            }
        }

        // 单选：把其他按钮取消
        /// <summary>
        /// 文本框响应已勾选
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private static void TbOnChecked(object sender, RoutedEventArgs e)
        {
            if (_isUpdating) return;
            if (sender is not ToggleButton tb || GetName(tb) is not { } group) return;

            _isUpdating = true;
            if (Groups.TryGetValue(group, out var list))
            {
                foreach (var item in list)
                {
                    if (item != tb)
                        item.IsChecked = false;
                }
            }
            _isUpdating = false;
        }

        // 禁止用户取消：仅在“用户点击”导致 Unchecked 时强制改回
        /// <summary>
        /// 文本框响应未勾选
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private static void TbOnUnchecked(object sender, RoutedEventArgs e)
        {
            if (_isUpdating) return;
            if (sender is not ToggleButton tb) return;

            _isUpdating = true;
            tb.IsChecked = true;
            _isUpdating = false;
        }

        #endregion

    }
}
