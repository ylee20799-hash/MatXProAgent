using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    InputVariable
    ///功能描述:  InputVariable.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// InputVariable.xaml 的交互逻辑
    /// </summary>
    public partial class InputVariable : UserControl
    {
        /// <summary>
        /// 初始化输入变量的新实例
        /// </summary>
        public InputVariable()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register("Label", typeof(string), typeof(InputVariable), new PropertyMetadata("Label"));

        /// <summary>
        /// 保存文本属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(InputVariable), new PropertyMetadata(null));

        /// <summary>
        /// 保存标签列宽度属性
        /// </summary>
        public static readonly DependencyProperty LabelColumnWidthProperty =
            DependencyProperty.Register("LabelColumnWidth", typeof(double), typeof(InputVariable), new PropertyMetadata(null));

        //public static readonly DependencyProperty VariableListProperty =
        //    DependencyProperty.Register("VariableList", typeof(ObservableCollection<string>), typeof(InputVariable), new PropertyMetadata(null));

        //public ObservableCollection<string> VariableList
        //{
        //    get => (ObservableCollection<string>)GetValue(VariableListProperty);
        //    set => SetValue(VariableListProperty, value);
        //}
        /// <summary>
        /// 获取或设置变量列表新建
        /// </summary>
        public ObservableCollection<string> VariableListNew
        {
            get => InputTextBox.AvailableVariables;
            set => InputTextBox.AvailableVariables = value;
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
        /// 获取或设置文本
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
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
        /// 输入文本框文本已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //PlaceholderTip.Visibility = string.IsNullOrEmpty(InputTextBox.Text)
            //    ? Visibility.Visible
            //    : Visibility.Collapsed;
        }
    }
}
