using System.Windows;
using AE.MatX.Model.Enums;
using System.Windows.Data;
using System.ComponentModel;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using static OfficeOpenXml.ExcelErrorValue;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    VolumeSelectView
    ///功能描述:  VolumeSelectView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// VolumeSelectView.xaml 的交互逻辑
    /// </summary>
    public partial class VolumeSelectView : UserControl, INotifyPropertyChanged
    {

        /// <summary>
        /// 初始化体积选择视图的新实例
        /// </summary>
        public VolumeSelectView()
        {
            InitializeComponent();

        }

        /// <summary>
        /// 设置单个点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SetSingle_Click(object sender, RoutedEventArgs e)
        { SelectedMode = InputMode.Single;
            SingleBtn.IsChecked = true;
            MultipleBtn.IsChecked = false;
        } 

        /// <summary>
        /// 设置多个点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SetMultiple_Click(object sender, RoutedEventArgs e) { SelectedMode = InputMode.Multiple; SingleBtn.IsChecked = false;
            MultipleBtn.IsChecked = true;
        }

        #region 依赖属性

        // 选中模式
        /// <summary>
        /// 保存选中模式属性
        /// </summary>
        public static readonly DependencyProperty SelectedModeProperty =
            DependencyProperty.Register("SelectedMode", typeof(InputMode), typeof(VolumeSelectView),
                new PropertyMetadata(InputMode.Multiple));

        /// <summary>
        /// 获取或设置选中模式
        /// </summary>
        public InputMode SelectedMode
        {
            get => (InputMode)GetValue(SelectedModeProperty);
            set => SetValue(SelectedModeProperty, value);
        }

        // 单输入文本
        /// <summary>
        /// 保存文本属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(VolumeSelectView),
                new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 获取或设置文本
        /// </summary>
        public int Text
        {
            get => (int)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        // 多输入文本集合
        /// <summary>
        /// 保存多项文本属性
        /// </summary>
        public static readonly DependencyProperty MultiTextProperty =
            DependencyProperty.Register("MultiText", typeof(ObservableCollection<int>), typeof(VolumeSelectView),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 获取或设置多项文本
        /// </summary>
        public ObservableCollection<int> MultiText
        {
            get => (ObservableCollection<int>)GetValue(MultiTextProperty);
            set => SetValue(MultiTextProperty, value);
        }

        // 单输入模板
        /// <summary>
        /// 保存单个输入模板属性
        /// </summary>
        public static readonly DependencyProperty SingleInputTemplateProperty =
            DependencyProperty.Register("SingleInputTemplate", typeof(DataTemplate), typeof(VolumeSelectView),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置单个输入模板
        /// </summary>
        public DataTemplate SingleInputTemplate
        {
            get => (DataTemplate)GetValue(SingleInputTemplateProperty);
            set => SetValue(SingleInputTemplateProperty, value);
        }

        // 多输入模板
        /// <summary>
        /// 保存多项输入模板属性
        /// </summary>
        public static readonly DependencyProperty MultiInputTemplateProperty =
            DependencyProperty.Register("MultiInputTemplate", typeof(DataTemplate), typeof(VolumeSelectView),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置多项输入模板
        /// </summary>
        public DataTemplate MultiInputTemplate
        {
            get => (DataTemplate)GetValue(MultiInputTemplateProperty);
            set => SetValue(MultiInputTemplateProperty, value);
        }

        #endregion

        #region INotifyPropertyChanged

        /// <summary>
        /// 通知属性已变更事件的订阅者
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 处理属性已变更事件
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        /// <summary>
        /// 文本框文本已变更
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox=sender as TextBox;
            if (textBox.Text == "0") return;

            for (int i =Convert.ToInt32(textBox.Tag) + 1; i < 8; i++)
            {
                MultiText[i] = MultiText[Convert.ToInt32(textBox.Tag)];
            }
        }
    }
    /*****************************************************************************
    ///类名称:    InputTemplateSelector
    ///功能描述:  封装输入模板选择器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装输入模板选择器的数据及相关操作
    /// </summary>
    public class InputTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// 获取或设置单个输入模板
        /// </summary>
        public DataTemplate SingleInputTemplate { get; set; }
        /// <summary>
        /// 获取或设置多项输入模板
        /// </summary>
        public DataTemplate MultiInputTemplate { get; set; }

        /// <summary>
        /// 选择模板
        /// </summary>
        /// <param name="item">项</param>
        /// <param name="container">容器</param>
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is InputMode mode)
            {
                return mode == InputMode.Single
                    ? SingleInputTemplate
                    : MultiInputTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }



    // 枚举-布尔转换器
    /*****************************************************************************
    ///类名称:    EnumBooleanConverter
    ///功能描述:  提供枚举布尔值转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供枚举布尔值转换器的数据转换
    /// </summary>
    public class EnumBooleanConverter : IValueConverter
    {


        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value?.Equals(parameter);
        }

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (bool)value ? parameter : Binding.DoNothing;
        }
    }




}



