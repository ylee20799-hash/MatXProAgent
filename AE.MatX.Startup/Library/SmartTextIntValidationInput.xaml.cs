using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    SmartTextIntValidationInput
    ///功能描述:  SmartTextIntValidationInput.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// SmartTextIntValidationInput.xaml 的交互逻辑
    /// </summary>
    public partial class SmartTextIntValidationInput : UserControl
    {
        // 可用的变量名称集合
        /// <summary>
        /// 获取或设置可用变量
        /// </summary>
        public IEnumerable<string> AvailableVariables
        {
            get { return (IEnumerable<string>)GetValue(AvailableVariablesProperty); }
            set { SetValue(AvailableVariablesProperty, value); }
        }
        /// <summary>
        /// 获取或设置占位符
        /// </summary>
        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }
        /// <summary>
        /// 获取或设置错误边框画刷
        /// </summary>
        public Brush ErrorBorderBrush
        {
            get => (Brush)GetValue(ErrorBorderBrushProperty);
            set => SetValue(ErrorBorderBrushProperty, value);
        }
        // 当前文本属性
        /// <summary>
        /// 获取或设置文本
        /// </summary>
        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
        /// <summary>
        /// 保存占位符属性
        /// </summary>
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register("Placeholder", typeof(string), typeof(SmartTextIntValidationInput), new PropertyMetadata("Please Enter..."));
        /// <summary>
        /// 保存可用变量属性
        /// </summary>
        public static readonly DependencyProperty AvailableVariablesProperty =
            DependencyProperty.Register("AvailableVariables", typeof(IEnumerable<string>),
                typeof(SmartTextIntValidationInput), new PropertyMetadata(Enumerable.Empty<string>()));
        /// <summary>
        /// 保存错误边框画刷属性
        /// </summary>
        public static readonly DependencyProperty ErrorBorderBrushProperty =
            DependencyProperty.Register("ErrorBorderBrush", typeof(Brush), typeof(SmartTextIntValidationInput), new PropertyMetadata(null));
        /// <summary>
        /// 保存文本属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(SmartTextIntValidationInput),
                new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 初始化智能文本整数验证输入的新实例
        /// </summary>
        public SmartTextIntValidationInput()
        {
            InitializeComponent();
            validationRule.Owner = this;
        }

        /// <summary>
        /// 输入文本框文本已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PlaceholderTip.Visibility = string.IsNullOrEmpty(InputTextBox.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
            UpdateSuggestions();
        }

        /// <summary>
        /// 更新建议
        /// </summary>
        private void UpdateSuggestions()
        {
            if (AvailableVariables == null || !AvailableVariables.Any())
            {
                SuggestionPopup.IsOpen = false;
                return;
            }
            var textBeforeCursor = InputTextBox.Text.Substring(0, InputTextBox.CaretIndex);
            var lastSeparatorIndex = textBeforeCursor
                .Select((c, i) => new { Char = c, Index = i })
                .LastOrDefault(x => !char.IsLetter(x.Char))?.Index ?? -1;
            var currentWordStart = lastSeparatorIndex + 1;
            var currentWord = textBeforeCursor.Substring(currentWordStart);
            if (string.IsNullOrEmpty(currentWord))
            {
                SuggestionPopup.IsOpen = false;
                return;
            }
            List<string> listName = new();
            List<string> matches = AvailableVariables
                .Where(v => v.StartsWith(currentWord, StringComparison.OrdinalIgnoreCase))
                .ToList();
            IEnumerable<string> where = AvailableVariables.Where(n => !matches.Contains(n));
            listName.AddRange(matches);
            listName.AddRange(where);
            if (listName.Any())
            {
                SuggestionListBox.ItemsSource = listName;
                SuggestionPopup.IsOpen = true;
                SuggestionListBox.SelectedIndex = 0;
            }
            else
            {
                SuggestionPopup.IsOpen = false;
            }
        }
        /// <summary>
        /// 输入文本框预览键按下
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void InputTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!SuggestionPopup.IsOpen) return;

            switch (e.Key)
            {
                case Key.Up:
                    if (SuggestionListBox.SelectedIndex > 0)
                        SuggestionListBox.SelectedIndex--;
                    e.Handled = true;
                    break;

                case Key.Down:
                    if (SuggestionListBox.SelectedIndex < SuggestionListBox.Items.Count - 1)
                        SuggestionListBox.SelectedIndex++;
                    e.Handled = true;
                    break;

                case Key.Enter:
                case Key.Tab:
                    if (SuggestionListBox.SelectedItem != null)
                    {
                        //SuggestionListBox_SelectionChanged(null, null);
                        SuggestionListBox_OnMouseDown(null, null);
                        e.Handled = true;
                    }
                    break;

                case Key.Escape:
                    SuggestionPopup.IsOpen = false;
                    e.Handled = true;
                    break;
            }
        }

        /// <summary>
        /// 处理属性已变更事件
        /// </summary>
        /// <param name="e">事件的附加数据</param>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == TextProperty && InputTextBox.Text != e.NewValue?.ToString())
            {
                InputTextBox.Text = e.NewValue?.ToString();
            }
        }

        /// <summary>
        /// 建议列表框响应鼠标按下
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SuggestionListBox_OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not null && sender is Grid grid)
            {
                if (grid.Children[0] is TextBlock textBlock)
                {
                    SuggestionListBox.SelectedItem = textBlock.Text;
                }
            }
            if (SuggestionListBox.SelectedItem == null) return;

            var selectedVariable = SuggestionListBox.SelectedItem.ToString();
            var textBeforeCursor = InputTextBox.Text.Substring(0, InputTextBox.CaretIndex);
            var textAfterCursor = InputTextBox.Text.Substring(InputTextBox.CaretIndex);

            // 查找最后一个分隔符
            var lastSeparatorIndex = textBeforeCursor
                .Select((c, i) => new { Char = c, Index = i })
                .LastOrDefault(x => !char.IsLetter(x.Char))?.Index ?? -1;
            var currentWordStart = lastSeparatorIndex + 1;

            // 替换当前单词为选中的变量
            InputTextBox.Text =
                textBeforeCursor.Substring(0, currentWordStart) +
                selectedVariable +
                textAfterCursor;
            InputTextBox.CaretIndex = currentWordStart + selectedVariable.Length;
            SuggestionPopup.IsOpen = false;
        }
    }
}
