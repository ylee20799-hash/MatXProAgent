using System.Windows;
using AE.MatX.Model.Enums;
using System.Windows.Data;
using System.Globalization;
using System.Windows.Controls;

namespace AE.MatX.Startup.Utility
{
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

        #region 模板

        /// <summary>
        /// 获取或设置单个输入模板
        /// </summary>
        public DataTemplate SingleInputTemplate { get; set; }
        /// <summary>
        /// 获取或设置多项输入模板
        /// </summary>
        public DataTemplate MultiInputTemplate { get; set; }

        #endregion

        #region 主要函数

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

        #endregion

    }

    /*****************************************************************************
    ///类名称:    EnumToBooleanConverter
    ///功能描述:  提供枚举目标布尔值转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供枚举目标布尔值转换器的数据转换
    /// </summary>
    public class EnumToBooleanConverter : IValueConverter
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
            return value?.Equals(parameter);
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
            return value?.Equals(true) == true ? parameter : Binding.DoNothing;
        }

    }
}
