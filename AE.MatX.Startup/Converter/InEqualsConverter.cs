using System.Windows.Data;
using System.Globalization;

namespace AE.MatX.Startup.Converter
{
    /*****************************************************************************
    ///类名称:    IntEqualsConverter
    ///功能描述:  提供整数比较相等转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供整数比较相等转换器的数据转换
    /// </summary>
    public class IntEqualsConverter : IValueConverter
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
            if (value == null || parameter == null) return false;
            return value.ToString() == parameter.ToString();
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
            if ((bool)value && parameter != null)
                return int.Parse(parameter.ToString());
            return Binding.DoNothing;
        }

    }
}
