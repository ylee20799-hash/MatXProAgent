using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    InputVariableName
    ///功能描述:  InputVariableName.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// InputVariableName.xaml 的交互逻辑
    /// </summary>
    public partial class InputVariableName : UserControl
    {
        /// <summary>
        /// 初始化输入变量名称的新实例
        /// </summary>
        public InputVariableName()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 保存标签属性
        /// </summary>
        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register("Label", typeof(string), typeof(InputVariableName), new PropertyMetadata("Label"));

        /// <summary>
        /// 保存文本属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(InputVariableName), new PropertyMetadata(null));

        /// <summary>
        /// 保存标签列宽度属性
        /// </summary>
        public static readonly DependencyProperty LabelColumnWidthProperty =
            DependencyProperty.Register("LabelColumnWidth", typeof(double), typeof(InputVariableName), new PropertyMetadata(null));

        /// <summary>
        /// 保存变量列表属性
        /// </summary>
        public static readonly DependencyProperty VariableListProperty =
            DependencyProperty.Register("VariableList", typeof(ObservableCollection<string>), typeof(InputVariableName), new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置变量列表
        /// </summary>
        public ObservableCollection<string> VariableList
        {
            get => (ObservableCollection<string>)GetValue(LabelProperty);
            set => SetValue(LabelProperty, value);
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

    }
}
