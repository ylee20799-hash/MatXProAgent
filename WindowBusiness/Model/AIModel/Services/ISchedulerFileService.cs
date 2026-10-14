namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    ISchedulerFileService
    ///功能描述:  提供调度器文件服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度器文件服务接口的业务服务
    /// </summary>
    public interface ISchedulerFileService
    {
        /// <summary>
        /// 处理流程调度器异步
        /// </summary>
        /// <param name="parameters">参数</param>
        Task<SchedulerProcessResult> ProcessSchedulerAsync(SchedulerParameterModel parameters);

        /// <summary>
        /// 解析调度输出
        /// </summary>
        SchedulingModel ParseSchedulingOutput();
    }
}
