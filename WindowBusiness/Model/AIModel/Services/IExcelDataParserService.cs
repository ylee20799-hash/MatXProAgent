using static WindowBusiness.Model.AIModel.DetailedProcessParameterReader;

namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    IExcelDataParserService
    ///功能描述:  提供电子表格数据解析器服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供电子表格数据解析器服务接口的业务服务
    /// </summary>
    public interface IExcelDataParserService
    {
        /// <summary>
        /// 解析处理流程参数
        /// </summary>
        /// <param name="excelResult">电子表格结果</param>
        /// <param name="processParametersDic">处理流程参数字典</param>
        void ParseProcessParameters(List<SampleProcessData> excelResult, Dictionary<int, ProcessParameters> processParametersDic);

        /// <summary>
        /// 解析处理流程配置
        /// </summary>
        /// <param name="excelResult">电子表格结果</param>
        /// <param name="processParametersDic">处理流程参数字典</param>
        List<LiquidPreparationParameter> ParseLiquidPreparation(List<SampleProcessData> excelResult);

        void ParseProcessConfig(List<SampleProcessData> excelResult, Dictionary<int, ProcessParameters> processParametersDic);
    }
}
