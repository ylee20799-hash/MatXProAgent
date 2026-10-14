using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    TagInputButton
    ///功能描述:  TagInputButton.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// TagInputButton.xaml 的交互逻辑
    /// </summary>
    public partial class TagInputButton : UserControl
    {
        /// <summary>
        /// 初始化标签输入按钮的新实例
        /// </summary>
        public TagInputButton()
        {
            InitializeComponent();
            //DefaultStyleKeyProperty.OverrideMetadata(typeof(TagInputButton),
            //    new FrameworkPropertyMetadata(typeof(TagInputButton)));
        }
        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty TagProperty =
            DependencyProperty.Register(
                "Tag",
                typeof(string),
                typeof(TagInputButton),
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
        /// 保存按钮命令属性
        /// </summary>
        public static readonly DependencyProperty ButtonCommandProperty =
            DependencyProperty.Register(
                "ButtonCommand",
                typeof(ICommand),
                typeof(TagInputButton),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置按钮命令
        /// </summary>
        public ICommand ButtonCommand
        {
            get { return (ICommand)GetValue(ButtonCommandProperty); }
            set { SetValue(ButtonCommandProperty, value); }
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
                typeof(TagInputButton),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置按钮文本
        /// </summary>
        public string ButtonText
        {
            get { return (string)GetValue(ButtonTextProperty); }
            set { SetValue(ButtonTextProperty, value); }
        }
        /// <summary>
        /// 保存按钮文本属性
        /// </summary>
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(
                "ButtonText",
                typeof(string),
                typeof(TagInputButton),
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
                typeof(TagInputButton),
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
    }
}
