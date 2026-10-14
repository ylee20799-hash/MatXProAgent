using System.Drawing;
using System.Windows;
using System.Windows.Data;
using System.Globalization;

namespace AE.MatX.Startup.Converter
{
    /*****************************************************************************
    ///类名称:    CheckForegroundKey
    ///功能描述:  封装检查前景键的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装检查前景键的数据及相关操作
    /// </summary>
    public class CheckForegroundKey : IValueConverter
    {

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isCheck)
            {
                if (isCheck)
                {
                    if (Application.Current.Resources.Contains("BlueSuperscript"))
                    {
                        return Application.Current.Resources["BlueSuperscript"];
                    }
                    else
                    {
                        return Brushes.Transparent;
                    }
                }
                else
                {
                    if (Application.Current.Resources.Contains("RedSuperscript"))
                    {
                        return Application.Current.Resources["RedSuperscript"];
                    }
                    else
                    {
                        return Brushes.Transparent;
                    }
                }
            }
            return Brushes.Transparent;
        }

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
