using System.Windows;
using System.Windows.Media.Imaging;

namespace AE.MatX.WpfLibrary.MessageBoxExt
{
    /*****************************************************************************
    ///类名称:    CustomMessageBoxWindow
    ///功能描述:  CustomMessageBoxWindow.xaml 的交互逻辑
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// CustomMessageBoxWindow.xaml 的交互逻辑
    /// </summary>
    public partial class CustomMessageBoxWindow : Window
    {
        #region Filed

        /// <summary>
        /// 显示的内容
        /// </summary>
        public string MessageBoxText { get; set; }

        /// <summary>
        /// 显示的图片
        /// </summary>
        ///
        public BitmapImage ImagePath { get; set; }

        /// <summary>
        /// 控制显示 OK 按钮
        /// </summary>
        public Visibility OkButtonVisibility { get; set; }

        /// <summary>
        /// 控制显示 Cacncel 按钮
        /// </summary>
        public Visibility CancelButtonVisibility { get; set; }

        /// <summary>
        /// 控制显示 Yes 按钮
        /// </summary>
        public Visibility YesButtonVisibility { get; set; }

        /// <summary>
        /// 控制显示 No 按钮
        /// </summary>
        public Visibility NoButtonVisibility { get; set; }

        /// <summary>
        /// 消息框的返回值
        /// </summary>
        public CustomMessageBoxResult Result { get; set; }

        #endregion Filed

        #region Constructor

        /// <summary>
        /// 初始化自定义消息框窗口的新实例
        /// </summary>
        public CustomMessageBoxWindow()
        {
            InitializeComponent();
            DataContext = this;

            OkButtonVisibility = Visibility.Collapsed;
            CancelButtonVisibility = Visibility.Collapsed;
            YesButtonVisibility = Visibility.Collapsed;
            NoButtonVisibility = Visibility.Collapsed;

            Result = CustomMessageBoxResult.None;
        }

        #endregion Constructor

        #region Method

        /// <summary>
        /// 横向偏移功能区窗口已关闭
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void DXRibbonWindow_Closed(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// 成功按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Result = CustomMessageBoxResult.OK;
            this.Close();
        }

        /// <summary>
        /// 是按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            Result = CustomMessageBoxResult.Yes;
            this.Close();
        }

        /// <summary>
        /// 无按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            Result = CustomMessageBoxResult.No;
            this.Close();
        }

        /// <summary>
        /// 判断取消按钮点击
        /// </summary>
        /// <param name="sender">触发事件的对象</param>
        /// <param name="e">事件的附加数据</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Result = CustomMessageBoxResult.Cancel;
            this.Close();
        }

        #endregion Method
    }
}
