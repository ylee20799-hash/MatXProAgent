using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    TagInput
    ///功能描述:  TagInput.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// TagInput.xaml 的交互逻辑
    /// </summary>
    public partial class TagInput : UserControl
    {
        /// <summary>
        /// 初始化标签输入的新实例
        /// </summary>
        public TagInput()
        {
            InitializeComponent();
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(TagInput),
            //    new FrameworkPropertyMetadata(typeof(TagInput)));
        }
        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty TagProperty =
            DependencyProperty.Register(
                "Tag",
                typeof(string),
                typeof(TagInput),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置标签
        /// </summary>
        public string Tag
        {
            get { return (string)GetValue(TagProperty); }
            set { SetValue(TagProperty, value); }
        }

        /// <summary>
        /// 获取或设置输入
        /// </summary>
        public string Input
        {
            get { return (string)GetValue(InputProperty); }
            set { SetValue(InputProperty, value); }
        }
        /// <summary>
        /// 保存输入属性
        /// </summary>
        public static readonly DependencyProperty InputProperty =
            DependencyProperty.Register(
                "Input",
                typeof(string),
                typeof(TagInput),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置提示
        /// </summary>
        public string Hint
        {
            get { return (string)GetValue(HintProperty); }
            set { SetValue(HintProperty, value); }
        }
        /// <summary>
        /// 保存提示属性
        /// </summary>
        public static readonly DependencyProperty HintProperty =
            DependencyProperty.Register(
                "Hint",
                typeof(string),
                typeof(TagInput),
                new PropertyMetadata(null));

        /// <summary>
        /// 文本框字符串获得焦点
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TextBoxStr_GotFocus(object sender, RoutedEventArgs e)
        {
            HintTextBlock.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// 文本框字符串丢失焦点
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TextBoxStr_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxStr.Text))
            {
                HintTextBlock.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// 提示文本代码块响应已加载
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void HintTextBlock_OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TextBoxStr.Text))
            {
                HintTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// 编号验证文本框
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void NumberValidationTextBox(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            // 允许数字、小数点和负号
            Regex regex = new Regex(@"^-?\d*\.?\d*$");
            TextBox textBox = sender as TextBox;

            // 模拟输入后的文本
            string proposedText = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength) + e.Text;

            e.Handled = !regex.IsMatch(proposedText);
        }
    }
}
