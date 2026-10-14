using System.Windows;
using AE.MatX.Model.Enums;
using System.ComponentModel;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace AE.MatX.Startup.Library
{
    /*****************************************************************************
    ///类名称:    CoefficientSelectView
    ///功能描述:  CoefficientSelectView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// CoefficientSelectView.xaml 的交互逻辑
    /// </summary>

    public partial class CoefficientSelectView : UserControl, INotifyPropertyChanged
    {

        /// <summary>
        /// 初始化系数选择视图的新实例
        /// </summary>
        public CoefficientSelectView()
        {
            InitializeComponent();

        }

        /// <summary>
        /// 设置单个点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SetSingle_Click(object sender, RoutedEventArgs e) => SelectedMode = InputMode.Single;

        /// <summary>
        /// 设置多个点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void SetMultiple_Click(object sender, RoutedEventArgs e) => SelectedMode = InputMode.Multiple;

        #region 依赖属性

        // 选中模式
        /// <summary>
        /// 保存选中模式属性
        /// </summary>
        public static readonly DependencyProperty SelectedModeProperty =
            DependencyProperty.Register("SelectedMode", typeof(InputMode), typeof(CoefficientSelectView),
                new PropertyMetadata(InputMode.Single));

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
            DependencyProperty.Register("Text", typeof(string), typeof(CoefficientSelectView),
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
            DependencyProperty.Register("MultiText", typeof(ObservableCollection<float>), typeof(CoefficientSelectView),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 获取或设置多项文本
        /// </summary>
        public ObservableCollection<float> MultiText
        {
            get => (ObservableCollection<float>)GetValue(MultiTextProperty);
            set => SetValue(MultiTextProperty, value);
        }

        // 单输入模板
        /// <summary>
        /// 保存单个输入模板属性
        /// </summary>
        public static readonly DependencyProperty SingleInputTemplateProperty =
            DependencyProperty.Register("SingleInputTemplate", typeof(DataTemplate), typeof(CoefficientSelectView),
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
            DependencyProperty.Register("MultiInputTemplate", typeof(DataTemplate), typeof(CoefficientSelectView),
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
    }
}

