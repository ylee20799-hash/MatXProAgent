namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    SchedulerProcessResult
    ///功能描述:  封装调度器处理流程结果的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装调度器处理流程结果的数据及相关操作
    /// </summary>
    public class SchedulerProcessResult
    {
        /// <summary>
        /// 获取或设置是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        public TimeSpan? Makespan { get; set; }

        /// <summary>
        /// 获取或设置错误消息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 获取或设置退出代码
        /// </summary>
        public int ExitCode { get; set; }

        /// <summary>
        /// 获取或设置输出已更新
        /// </summary>
        public bool OutputUpdated { get; set; }

        /// <summary>
        /// 获取或设置标准输出
        /// </summary>
        public string StandardOutput { get; set; } = string.Empty;

        /// <summary>
        /// 获取或设置标准错误
        /// </summary>
        public string StandardError { get; set; } = string.Empty;
    }
}
