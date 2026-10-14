namespace WindowBusiness.Model.AIModel.Services
{
    /*****************************************************************************
    ///类名称:    ISchedulerParameterService
    ///功能描述:  提供调度器参数服务接口的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度器参数服务接口的业务服务
    /// </summary>
    public interface ISchedulerParameterService
    {
        /// <summary>
        /// 设置调度器参数
        /// </summary>
        /// <param name="processParameters">处理流程参数</param>
        /// <param name="schedulerModel">调度器模型</param>
        void SetSchedulerParameters(Dictionary<int, ProcessParameters> processParameters, SchedulerParameterModel schedulerModel);
    }
}
