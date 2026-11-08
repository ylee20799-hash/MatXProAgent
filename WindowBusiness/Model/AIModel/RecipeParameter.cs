using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    RecipeParameter
    ///功能描述:  封装配方参数的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装配方参数的数据及相关操作
    /// </summary>
    public class RecipeParameter
    {
        /// <summary>
        /// 获取或设置来源实验器皿
        /// </summary>
        public string SourceLabware { get; set; }
        /// <summary>
        /// 获取或设置来源孔位
        /// </summary>
        public int SourceWell { get; set; }
        /// <summary>
        /// 获取或设置体积
        /// </summary>
        public decimal Volum { get; set; }
        public decimal DispenseHeight { get; set; }
        public decimal DispenseSpeed { get; set; }
        /// <summary>
        /// 获取或设置目标实验器皿
        /// </summary>
        public string DestinationLabware { get; set; }
        /// <summary>
        /// 获取或设置目标孔位
        /// </summary>
        public int DestinationWell { get; set; }
    }
}
