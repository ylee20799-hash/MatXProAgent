using System.Windows.Data;
using System.Globalization;
using WindowBusiness.Model;
using AE.MatX.Startup.ViewModel.PGACommandsViewModel;

namespace AE.MatX.Startup.Converter
{
    /*****************************************************************************
    ///类名称:    IndentWidthConverter
    ///功能描述:  提供缩进宽度转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供缩进宽度转换器的数据转换
    /// </summary>
    public class IndentWidthConverter : IMultiValueConverter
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
            if (values.Length >= 2 &&
                values[0] is double treeViewWidth &&
                values[1] is TreeNodeBase vm)
            {
                int level = 0;
                if (DelegateCenterUI.FindLevel != null)
                {
                    var delegates = DelegateCenterUI.FindLevel.GetInvocationList();
                    foreach (Func<TreeNodeBase, int> de in delegates)
                    {
                        if (de.Invoke(vm) < 0)
                        {
                            continue;
                        }
                        else
                        {
                            level = de.Invoke(vm);
                            break;
                        }
                    }
                }
                double indent = 40 * level;
                double w = Math.Max(0, treeViewWidth - indent - 35);
                int min = 650;
                if (vm is AspirateViewModel or DispenseViewModel or MixViewModel)
                {
                    min = 800;
                }
                return w < min ? min : w;
            }
            return values[0];
        }

        /// <summary>
        /// 转换返回
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetTypes">目标类型</param>
        /// <param name="parameter">调用时传入的附加参数</param>
        /// <param name="culture">转换使用的区域与语言设置</param>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();

    }
}
