namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    IntelligentSchedulingRequest
    ///功能描述:  封装智能调度请求的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装智能调度请求的数据及相关操作
    /// </summary>
    public enum ExcelRequestMode
    {
        IntelligentScheduling,
        LiquidPreparation
    }

    public class IntelligentSchedulingRequest
    {
        /// <summary>
        /// 获取或设置电子表格路径
        /// </summary>
        public string ExcelPath { get; set; } = string.Empty;

        public ExcelRequestMode Mode { get; set; } = ExcelRequestMode.IntelligentScheduling;
    }
}
