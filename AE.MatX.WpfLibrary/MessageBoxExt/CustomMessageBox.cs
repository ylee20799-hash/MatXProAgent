using System.Windows;
using System.Windows.Media.Imaging;

namespace AE.MatX.WpfLibrary.MessageBoxExt
{
    /*****************************************************************************
    ///类名称:    CustomMessageBox
    ///功能描述:  封装自定义消息框的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装自定义消息框的数据及相关操作
    /// </summary>
    public class CustomMessageBox
    {
        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="messageBoxText">消息框文本</param>
        /// <param name="messageBoxButton">消息框按钮</param>
        /// <param name="messageBoxImage">消息框图像</param>
        public static CustomMessageBoxResult Show(string messageBoxText, CustomMessageBoxButton messageBoxButton, CustomMessageBoxIcon messageBoxImage)
        {
            CustomMessageBoxWindow window = new CustomMessageBoxWindow();
            window.Topmost = true;
            window.MessageBoxText = messageBoxText;
            switch (messageBoxImage)
            {
                case CustomMessageBoxIcon.None:
                    window.ImagePath = new BitmapImage(new Uri("Images/None.png", UriKind.Relative));
                    break;
                case CustomMessageBoxIcon.Success:
                    window.ImagePath = new BitmapImage(new Uri("Images/Success.png", UriKind.Relative));
                    break;
                case CustomMessageBoxIcon.Question:
                    window.ImagePath = new BitmapImage(new Uri("Images/question.png", UriKind.Relative));
                    break;
                case CustomMessageBoxIcon.Error:
                    window.ImagePath = new BitmapImage(new Uri("Images/Error.png", UriKind.Relative));
                    break;
                case CustomMessageBoxIcon.Warning:
                    window.ImagePath = new BitmapImage(new Uri("Images/Warning.png", UriKind.Relative));
                    break;
            }
            switch (messageBoxButton)
            {
                case CustomMessageBoxButton.OK:
                    window.OkButtonVisibility = Visibility.Visible;
                    break;

                case CustomMessageBoxButton.OKCancel:
                    window.OkButtonVisibility = Visibility.Visible;
                    window.CancelButtonVisibility = Visibility.Visible;
                    break;

                case CustomMessageBoxButton.YesNo:
                    window.YesButtonVisibility = Visibility.Visible;
                    window.NoButtonVisibility = Visibility.Visible;
                    break;

                case CustomMessageBoxButton.YesNoCancel:
                    window.YesButtonVisibility = Visibility.Visible;
                    window.NoButtonVisibility = Visibility.Visible;
                    window.CancelButtonVisibility = Visibility.Visible;
                    break;

                default:
                    window.OkButtonVisibility = Visibility.Visible;
                    break;
            }

            window.ShowDialog();
            return window.Result;
        }
    }

    #region Enum Class
    /*****************************************************************************
    ///类名称:    CustomMessageBoxButton
    ///功能描述:  显示按钮类型
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 显示按钮类型
    /// </summary>
    public enum CustomMessageBoxButton
    {
        /// <summary>
        /// 表示成功选项
        /// </summary>
        OK = 0,
        /// <summary>
        /// 表示成功取消选项
        /// </summary>
        OKCancel = 1,
        /// <summary>
        /// 表示是无选项
        /// </summary>
        YesNo = 2,
        /// <summary>
        /// 表示是无取消选项
        /// </summary>
        YesNoCancel = 3
    }
    /*****************************************************************************
    ///类名称:    CustomMessageBoxResult
    ///功能描述:  消息框的返回值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 消息框的返回值
    /// </summary>
    public enum CustomMessageBoxResult
    {
        //用户直接关闭了消息窗口
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,

        //用户点击确定按钮
        /// <summary>
        /// 表示成功选项
        /// </summary>
        OK = 1,

        //用户点击取消按钮
        /// <summary>
        /// 表示取消选项
        /// </summary>
        Cancel = 2,

        //用户点击是按钮
        /// <summary>
        /// 表示是选项
        /// </summary>
        Yes = 3,

        //用户点击否按钮
        /// <summary>
        /// 表示无选项
        /// </summary>
        No = 4
    }
    /*****************************************************************************
    ///类名称:    CustomMessageBoxIcon
    ///功能描述:  图标类型
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/

    /// <summary>
    /// 图标类型
    /// </summary>
    public enum CustomMessageBoxIcon
    {
        /// <summary>
        /// 表示无选项
        /// </summary>
        None = 0,
        /// <summary>
        /// 表示错误选项
        /// </summary>
        Error = 1,
        /// <summary>
        /// 表示问题选项
        /// </summary>
        Question = 2,
        /// <summary>
        /// 表示警告选项
        /// </summary>
        Warning = 3,
        /// <summary>
        /// 表示成功选项
        /// </summary>
        Success = 4,
    }

    #endregion Enum Class
}