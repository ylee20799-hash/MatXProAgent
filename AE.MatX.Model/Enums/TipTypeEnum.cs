using System.ComponentModel;

namespace WindowBusiness.Enums
{
    /*****************************************************************************
    ///类名称:    TipTypeEnum
    ///功能描述:  定义吸头类型枚举的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义吸头类型枚举的可选取值
    /// </summary>
    public enum TipTypeEnum
    {
        /// <summary>
        /// 表示五十选项
        /// </summary>
        [Description("50µL")]
        Fifty = 1,
        /// <summary>
        /// 表示二一百选项
        /// </summary>
        [Description("200µL")]
        TwoHundred = 2,
        /// <summary>
        /// 表示一千选项
        /// </summary>
        [Description("1000µL")]
        Thousand = 3
    }
}
