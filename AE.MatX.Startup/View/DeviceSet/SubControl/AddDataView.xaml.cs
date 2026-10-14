using System.Windows;
using System.Collections;
using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet
{
    /*****************************************************************************
    ///类名称:    AddDataView
    ///功能描述:  AddDataView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// AddDataView.xaml 的交互逻辑
    /// </summary>
    public partial class AddDataView : UserControl
    {
        #region Dependency Properties - Data Binding

        /// <summary>
        /// 保存数据来源属性
        /// </summary>
        public static readonly DependencyProperty DataSourceProperty =
            DependencyProperty.Register(
                "DataSource",
                typeof(IEnumerable),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置数据来源
        /// </summary>
        public IEnumerable DataSource
        {
            get { return (IEnumerable)GetValue(DataSourceProperty); }
            set { SetValue(DataSourceProperty, value); }
        }

        /// <summary>
        /// 保存数据项属性
        /// </summary>
        public static readonly DependencyProperty DataItemProperty =
            DependencyProperty.Register(
                "DataItem",
                typeof(object),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置数据项
        /// </summary>
        public object DataItem
        {
            get { return (object)GetValue(DataItemProperty); }
            set { SetValue(DataItemProperty, value); }
        }
        /// <summary>
        /// 保存双击点击回调属性
        /// </summary>
        public static readonly DependencyProperty DoubleClickCallbackProperty =
            DependencyProperty.Register(
                "DoubleClickCallback",
                typeof(Action<object>),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置双击点击回调
        /// </summary>
        public Action<object> DoubleClickCallback
        {
            get { return (Action<object>)GetValue(DoubleClickCallbackProperty); }
            set { SetValue(DoubleClickCallbackProperty, value); }
        }

        #endregion

        #region Commands

        /// <summary>
        /// 保存添加命令属性
        /// </summary>
        public static readonly DependencyProperty AddCommandProperty =
            DependencyProperty.Register(
                nameof(AddCommand),
                typeof(ICommand),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置添加命令
        /// </summary>
        public ICommand AddCommand
        {
            get { return (ICommand)GetValue(AddCommandProperty); }
            set { SetValue(AddCommandProperty, value); }
        }

        /// <summary>
        /// 保存保存命令属性
        /// </summary>
        public static readonly DependencyProperty SaveCommandProperty =
            DependencyProperty.Register(
                nameof(SaveCommand),
                typeof(ICommand),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置保存命令
        /// </summary>
        public ICommand SaveCommand
        {
            get => (ICommand)GetValue(SaveCommandProperty);
            set => SetValue(SaveCommandProperty, value);
        }

        /// <summary>
        /// 保存转运命令属性
        /// </summary>
        public static readonly DependencyProperty TransferCommandProperty =
            DependencyProperty.Register(
                nameof(TransferCommand),
                typeof(ICommand),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置转运命令
        /// </summary>
        public ICommand TransferCommand
        {
            get => (ICommand)GetValue(TransferCommandProperty);
            set => SetValue(TransferCommandProperty, value);
        }

        #endregion

        #region Command Parameters

        /// <summary>
        /// 保存数组参数属性
        /// </summary>
        public static readonly DependencyProperty ArrayParameterProperty =
            DependencyProperty.Register(
                nameof(AddParameter),
                typeof(object),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置添加参数
        /// </summary>
        public object AddParameter
        {
            get => (object)GetValue(ArrayParameterProperty);
            set => SetValue(ArrayParameterProperty, value);
        }

        /// <summary>
        /// 保存保存参数属性
        /// </summary>
        public static readonly DependencyProperty SaveParameterProperty =
            DependencyProperty.Register(
                nameof(SaveParameter),
                typeof(object),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置保存参数
        /// </summary>
        public object SaveParameter
        {
            get => (object)GetValue(SaveParameterProperty);
            set => SetValue(SaveParameterProperty, value);
        }

        /// <summary>
        /// 保存转运参数属性
        /// </summary>
        public static readonly DependencyProperty TransferParameterProperty =
            DependencyProperty.Register(
                nameof(TransferParameter),
                typeof(object),
                typeof(AddDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置转运参数
        /// </summary>
        public object TransferParameter
        {
            get => (object)GetValue(TransferParameterProperty);
            set => SetValue(TransferParameterProperty, value);
        }

        #endregion

        #region Button Visibility Properties
        /// <summary>
        /// 保存是否保存按钮可见状态属性
        /// </summary>
        public static readonly DependencyProperty IsSaveButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(SaveButtonVisible),
                typeof(Visibility),
                typeof(AddDataView),
                new PropertyMetadata(Visibility.Visible));
        /// <summary>
        /// 获取或设置保存按钮可见状态
        /// </summary>
        public Visibility SaveButtonVisible
        {
            get => (Visibility)GetValue(IsSaveButtonVisibleProperty);
            set => SetValue(IsSaveButtonVisibleProperty, value);
        }

        /// <summary>
        /// 保存是否转运按钮可见状态属性
        /// </summary>
        public static readonly DependencyProperty IsTransferButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(TransferButtonVisible),
                typeof(Visibility),
                typeof(AddDataView),
                new PropertyMetadata(Visibility.Visible));
        /// <summary>
        /// 获取或设置转运按钮可见状态
        /// </summary>
        public Visibility TransferButtonVisible
        {
            get => (Visibility)GetValue(IsTransferButtonVisibleProperty);
            set => SetValue(IsTransferButtonVisibleProperty, value);
        }

        #endregion

        #region Constructor

        /// <summary>
        /// 初始化添加数据视图的新实例
        /// </summary>
        public AddDataView()
        {
            InitializeComponent();
        }

        #endregion

        /// <summary>
        /// 当前数据网格响应鼠标双击点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void MyDataGrid_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            DoubleClickCallback?.Invoke(DataItem);
        }
    }
}
