using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    ComboBoxField
    ///功能描述:  ComboBoxField.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// ComboBoxField.xaml 的交互逻辑
    /// </summary>
    public partial class ComboBoxField : UserControl
    {
        /// <summary>
        /// 初始化组合框框字段的新实例
        /// </summary>
        public ComboBoxField()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register("Label", typeof(string), typeof(ComboBoxField), new PropertyMetadata("Label"));
        /// <summary>
        /// 保存标签列宽度属性
        /// </summary>
        public static readonly DependencyProperty LabelColumnWidthProperty =
            DependencyProperty.Register("LabelColumnWidth", typeof(double), typeof(ComboBoxField), new PropertyMetadata(null));

        /// <summary>
        /// 保存组合框框来源属性
        /// </summary>
        public static readonly DependencyProperty ComboBoxSourceProperty =
            DependencyProperty.Register("ComboBoxSource", typeof(ObservableCollection<string>), typeof(ComboBoxField), new PropertyMetadata(new ObservableCollection<string>()));
        /// <summary>
        /// 保存组合框框文本属性
        /// </summary>
        public static readonly DependencyProperty ComboBoxTextProperty =
            DependencyProperty.Register("ComboBoxText", typeof(string), typeof(ComboBoxField), new PropertyMetadata());
        /// <summary>
        /// 获取或设置标签
        /// </summary>
        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
        }
        /// <summary>
        /// 获取或设置组合框框来源
        /// </summary>
        public ObservableCollection<string> ComboBoxSource
        {
            get => (ObservableCollection<string>)GetValue(ComboBoxSourceProperty);
            set => SetValue(ComboBoxSourceProperty, value);
        }
        /// <summary>
        /// 获取或设置组合框框文本
        /// </summary>
        public string ComboBoxText
        {
            get => (string)GetValue(ComboBoxTextProperty);
            set => SetValue(ComboBoxTextProperty, value);
        }
        /// <summary>
        /// 获取或设置标签列宽度
        /// </summary>
        public double LabelColumnWidth
        {
            get => (double)GetValue(LabelColumnWidthProperty);
            set => SetValue(LabelColumnWidthProperty, value);
        }

        /// <summary>
        /// 搜索组合框框文本已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SearchComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var comboBox = sender as ComboBox;

            // 只有当ComboBox获得键盘焦点时才处理
            if (comboBox.IsKeyboardFocusWithin)
            {
                // 保持下拉框打开
                comboBox.IsDropDownOpen = true;

                // 获取内部的TextBox
                var textBox = comboBox.Template.FindName("PART_EditableTextBox", comboBox) as TextBox;
                if (textBox != null)
                {
                    // 更新ViewModel中的搜索文本
                    foreach (var item in ComboBoxSource.ToList())
                    {
                        if (item.Contains(textBox.Text) && textBox.Text != item)
                        {
                            ComboBoxSource.Remove(item);
                            ComboBoxSource.Insert(0, item);
                        }
                    }
                }
            }
        }
    }
}
