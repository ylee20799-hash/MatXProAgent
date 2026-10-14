using System.Windows.Data;
using System.Globalization;
using System.Windows.Media;

namespace AE.MatX.Startup.Converter
{
    /*****************************************************************************
    ///类名称:    BoolToImageConverter
    ///功能描述:  提供布尔值目标图像转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供布尔值目标图像转换器的数据转换
    /// </summary>
    public class BoolToImageConverter : IMultiValueConverter
    {

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="values">值</param>
        /// <param name="targetType">目标数据类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 3) return null!;
            var isActive = (bool)values[0];
            var normal = values[1] as string;
            var active = values[2] as string;
            return new ImageSourceConverter().ConvertFromString(isActive ? active : normal)!;
        }

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetTypes">目标类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();

    }
}
