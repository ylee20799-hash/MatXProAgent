using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Collections.Generic;
using WindowBusiness.Model.LabWareDropHelerModel;

namespace AE.MatX.Startup.Utility
{
    /*****************************************************************************
    ///类名称:    ContainerTemplateSelector
    ///功能描述:  封装容器模板选择器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装容器模板选择器的数据及相关操作
    /// </summary>
    public class ContainerTemplateSelector : DataTemplateSelector
    {
        /// <summary>
        /// 获取或设置五十吸头框模板
        /// </summary>
        public DataTemplate FiftyTipBoxTemplate { get; set; }
        /// <summary>
        /// 获取或设置二一百吸头框模板
        /// </summary>
        public DataTemplate TwoHundredTipBoxTemplate { get; set; }
        /// <summary>
        /// 获取或设置一一千吸头框模板
        /// </summary>
        public DataTemplate OneThousandTipBoxTemplate { get; set; }
        /// <summary>
        /// 获取或设置九十六孔位模板
        /// </summary>
        public DataTemplate NinetySixWellTemplate { get; set; }
        /// <summary>
        /// 获取或设置六孔位模板
        /// </summary>
        public DataTemplate SixWellTemplate { get; set; }
        /// <summary>
        /// 获取或设置十二孔位模板
        /// </summary>
        public DataTemplate TwelveWellTemplate { get; set; }
        /// <summary>
        /// 获取或设置实验器皿默认值模板
        /// </summary>
        public DataTemplate LabwareDefaultTemplate { get; set;}

        /// <summary>
        /// 选择模板
        /// </summary>
        /// <param name="item">项</param>
        /// <param name="container">容器</param>
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is LabwareModel model)
            {
                return model.Type switch
                {
                    "50µL" => FiftyTipBoxTemplate,
                    "200µL" => TwoHundredTipBoxTemplate,
                    "1000µL" => OneThousandTipBoxTemplate,
                    "4ml 96-well Microplate" => NinetySixWellTemplate,
                    "6-well Reagent Rack" => SixWellTemplate,
                    "12-well Reagent Rack" => TwelveWellTemplate
                    ,_ => LabwareDefaultTemplate
                    //_ => FiftyTipBoxTemplate // 默认模板
                };
            }
            return base.SelectTemplate(item, container);
        }
    }
}
