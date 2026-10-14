using System.Windows;
using Microsoft.Win32;
using System.Windows.Media;
using System.Windows.Controls;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    SelectFile
    ///功能描述:  SelectFile.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// SelectFile.xaml 的交互逻辑
    /// </summary>
    public partial class SelectFile : UserControl
    {
        /// <summary>
        /// 初始化选择文件的新实例
        /// </summary>
        public SelectFile()
        {
            InitializeComponent();

        }

        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register("Label", typeof(string), typeof(SelectFile), new PropertyMetadata("Label"));

        /// <summary>
        /// 保存占位符属性
        /// </summary>
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register("Placeholder", typeof(string), typeof(SelectFile), new PropertyMetadata("Please Enter..."));

        /// <summary>
        /// 保存文本属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(SelectFile),
            new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        //public static readonly DependencyProperty FontFamilyProperty =
        //    DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(SelectFile), new PropertyMetadata(null));

        /// <summary>
        /// 保存标签列宽度属性
        /// </summary>
        public static readonly DependencyProperty LabelColumnWidthProperty =
            DependencyProperty.Register("LabelColumnWidth", typeof(double), typeof(SelectFile), new PropertyMetadata(null));

        /// <summary>
        /// 保存错误边框画刷属性
        /// </summary>
        public static readonly DependencyProperty ErrorBorderBrushProperty =
            DependencyProperty.Register("ErrorBorderBrush", typeof(Brush), typeof(SelectFile), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置错误边框画刷
        /// </summary>
        public Brush ErrorBorderBrush
        {
            get => (Brush)GetValue(ErrorBorderBrushProperty);
            set => SetValue(ErrorBorderBrushProperty, value);
        }
        /// <summary>
        /// 获取或设置标签
        /// </summary>
        public string Label
        {
            get => (string)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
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
        /// 获取或设置文本
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        //public FontFamily FontFamily
        //{
        //    get => (FontFamily)GetValue(FontFamilyProperty);
        //    set => SetValue(FontFamilyProperty, value);
        //}

        /// <summary>
        /// 获取或设置标签列宽度
        /// </summary>
        public double LabelColumnWidth
        {
            get => (double)GetValue(LabelColumnWidthProperty);
            set => SetValue(LabelColumnWidthProperty, value);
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
        }

        /// <summary>
        /// 浏览按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog();
            dialog.Title = "选择文件夹";

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                Text = dialog.FolderName;
            }
        }
    }
}
