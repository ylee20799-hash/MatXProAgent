using System.Windows;
using WindowBusiness.Model;
using System.Windows.Controls;
using WindowBusiness.Utillity;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    TipSelectView
    ///功能描述:  ShortcutKeyView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// ShortcutKeyView.xaml 的交互逻辑
    /// </summary>
    public partial class TipSelectView : UserControl
    {
        /// <summary>
        /// 保存选择吸头属性
        /// </summary>
        public static readonly DependencyProperty SelectTipsProperty =
            DependencyProperty.Register(
                "SelectTips",
                typeof(HashSet<int>),
                typeof(TipSelectView),
                new PropertyMetadata());
        /// <summary>
        /// 获取或设置选择吸头
        /// </summary>
        public HashSet<int> SelectTips
        {
            get { return (HashSet<int>)GetValue(SelectTipsProperty); }
            set { SetValue(SelectTipsProperty, value); }
        }
        public event EventHandler? TipsSelectionChanged;

        /// <summary>
        /// 初始化吸头选择视图的新实例
        /// </summary>
        public TipSelectView()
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
            if (sender is CheckBox checkBox)
            {
                if (checkBox.IsChecked == true)
                {
                    SelectTips.Add(Convert.ToInt32(checkBox.DataContext));
                }
                else
                {
                    SelectTips.Remove(Convert.ToInt32(checkBox.DataContext));
                }
                TipsSelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// 用户控件已加载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
           var tips= SelectTips.ToList();
            foreach (var tip in tips)
            {
                var checkBox = FindName($"CheckBox_Tip{tip}") as CheckBox;
                if (checkBox != null)
                {
                    checkBox.IsChecked = true;
                }
            }
        }
    }
}
