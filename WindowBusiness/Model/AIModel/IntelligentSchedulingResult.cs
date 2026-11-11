using WindowBusiness.Model;
using System.Collections.ObjectModel;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    IntelligentSchedulingResult
    ///功能描述:  封装智能调度结果的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装智能调度结果的数据及相关操作
    /// </summary>
    public class IntelligentSchedulingResult
    {
        /// <summary>
        /// 获取或设置是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        public TimeSpan? Makespan { get; set; }

        public ExcelRequestMode Mode { get; set; } = ExcelRequestMode.IntelligentScheduling;

        public List<LiquidPreparationParameter> RecipeParameters { get; set; } = new();

        /// <summary>
        /// 获取或设置错误消息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 获取或设置处理流程参数字典
        /// </summary>
        public Dictionary<int, ProcessParameters> ProcessParametersDic { get; set; } = new();

        /// <summary>
        /// 获取或设置调度器参数模型
        /// </summary>
        public SchedulerParameterModel SchedulerParameterModel { get; set; } = new();

        /// <summary>
        /// 获取或设置调度模型
        /// </summary>
        public SchedulingModel SchedulingModel { get; set; }

        /// <summary>
        /// 获取或设置树形节点
        /// </summary>
        public ObservableCollection<TreeNodeBase> TreeNodes { get; set; } = new();
    }
}
