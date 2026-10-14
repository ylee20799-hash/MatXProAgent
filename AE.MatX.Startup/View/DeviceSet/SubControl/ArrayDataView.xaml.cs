using System.Windows;
using System.Collections;
using System.Windows.Input;
using System.Windows.Controls;

namespace AE.MatX.Startup.View.DeviceSet
{
    /*****************************************************************************
    ///类名称:    ArrayDataView
    ///功能描述:  ArrayDataView.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// ArrayDataView.xaml 的交互逻辑
    /// </summary>
    public partial class ArrayDataView : UserControl
    {
        #region Dependency Properties - Data Binding

        /// <summary>
        /// 保存数据来源属性
        /// </summary>
        public static readonly DependencyProperty DataSourceProperty =
            DependencyProperty.Register(
                "DataSource",
                typeof(IEnumerable),
                typeof(ArrayDataView),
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
                typeof(ArrayDataView),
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
                typeof(ArrayDataView),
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
        /// 保存数组命令属性
        /// </summary>
        public static readonly DependencyProperty ArrayCommandProperty =
            DependencyProperty.Register(
                nameof(ArrayCommand),
                typeof(ICommand),
                typeof(ArrayDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置数组命令
        /// </summary>
        public ICommand ArrayCommand
        {
            get { return (ICommand)GetValue(ArrayCommandProperty); }
            set { SetValue(ArrayCommandProperty, value); }
        }

        /// <summary>
        /// 保存重新排列命令属性
        /// </summary>
        public static readonly DependencyProperty RearrayCommandProperty =
            DependencyProperty.Register(
                nameof(RearrayCommand),
                typeof(ICommand),
                typeof(ArrayDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置重新排列命令
        /// </summary>
        public ICommand RearrayCommand
        {
            get => (ICommand)GetValue(RearrayCommandProperty);
            set => SetValue(RearrayCommandProperty, value);
        }

        /// <summary>
        /// 保存保存命令属性
        /// </summary>
        public static readonly DependencyProperty SaveCommandProperty =
            DependencyProperty.Register(
                nameof(SaveCommand),
                typeof(ICommand),
                typeof(ArrayDataView),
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
                typeof(ArrayDataView),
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
                nameof(ArrayParameter),
                typeof(object),
                typeof(ArrayDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置数组参数
        /// </summary>
        public object ArrayParameter
        {
            get => (object)GetValue(ArrayParameterProperty);
            set => SetValue(ArrayParameterProperty, value);
        }

        /// <summary>
        /// 保存重新排列参数属性
        /// </summary>
        public static readonly DependencyProperty RearrayParameterProperty =
            DependencyProperty.Register(
                nameof(RearrayParameter),
                typeof(object),
                typeof(ArrayDataView),
                new PropertyMetadata(null));
        /// <summary>
        /// 获取或设置重新排列参数
        /// </summary>
        public object RearrayParameter
        {
            get => (object)GetValue(RearrayParameterProperty);
            set => SetValue(RearrayParameterProperty, value);
        }

        /// <summary>
        /// 保存保存参数属性
        /// </summary>
        public static readonly DependencyProperty SaveParameterProperty =
            DependencyProperty.Register(
                nameof(SaveParameter),
                typeof(object),
                typeof(ArrayDataView),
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
                typeof(ArrayDataView),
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
        /// 保存是否数组按钮可见状态属性
        /// </summary>
        public static readonly DependencyProperty IsArrayButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(ArrayButtonVisible),
                typeof(Visibility),
                typeof(ArrayDataView),
                new PropertyMetadata(Visibility.Visible));
        /// <summary>
        /// 获取或设置数组按钮可见状态
        /// </summary>
        public Visibility ArrayButtonVisible
        {
            get => (Visibility)GetValue(IsArrayButtonVisibleProperty);
            set => SetValue(IsArrayButtonVisibleProperty, value);
        }

        /// <summary>
        /// 保存是否重新排列按钮可见状态属性
        /// </summary>
        public static readonly DependencyProperty IsRearrayButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(RearrayButtonVisible),
                typeof(Visibility),
                typeof(ArrayDataView),
                new PropertyMetadata(Visibility.Collapsed));
        /// <summary>
        /// 获取或设置重新排列按钮可见状态
        /// </summary>
        public Visibility RearrayButtonVisible
        {
            get => (Visibility)GetValue(IsRearrayButtonVisibleProperty);
            set => SetValue(IsRearrayButtonVisibleProperty, value);
        }

        /// <summary>
        /// 保存是否保存按钮可见状态属性
        /// </summary>
        public static readonly DependencyProperty IsSaveButtonVisibleProperty =
            DependencyProperty.Register(
                nameof(SaveButtonVisible),
                typeof(Visibility),
                typeof(ArrayDataView),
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
                typeof(ArrayDataView),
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
        /// 初始化数组数据视图的新实例
        /// </summary>
        public ArrayDataView()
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
