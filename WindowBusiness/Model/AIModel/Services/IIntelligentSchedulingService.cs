namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    IIntelligentSchedulingService
    ///功能描述:  提供智能调度服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供智能调度服务接口的业务服务
    /// </summary>
    public interface IIntelligentSchedulingService
    {
        /// <summary>
        /// 执行异步
        /// </summary>
        /// <param name="request">请求</param>
        Task<IntelligentSchedulingResult> ExecuteAsync(IntelligentSchedulingRequest request);

        Task<IntelligentSchedulingResult> ExtractAsync(IntelligentSchedulingRequest request);

        Task<IntelligentSchedulingResult> ExecuteAsync(IntelligentSchedulingResult extracted, IProgress<string>? progress = null);
    }
}
