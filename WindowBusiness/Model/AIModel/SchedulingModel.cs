using WindowBusiness.Interfaces;

namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    SchedulingModel
    ///功能描述:  提供调度模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供调度模型的模型的数据与状态
    /// </summary>
    public class SchedulingModel
    {

        /// <summary>
        /// 获取或设置字母
        /// </summary>
        public List<string> Alphabet { get; set; }
        /// <summary>
        /// 获取或设置状态转换
        /// </summary>
        public List<StateTransition> Transitions { get; set; }
        /// <summary>
        /// 获取或设置退火等待转运计划
        /// </summary>
        public List<WftTranPlan> WftTranPlans { get; set; } = new();
        /// <summary>
        /// 获取或设置真空干燥转运计划
        /// </summary>
        public List<VcdTransPlan> VcdTransPlans { get; set; } = new();
        /// <summary>
        /// 获取或设置涂膜退火计时器计划
        /// </summary>
        public List<CoatAnnealTimerPlan> CoatAnnealTimerPlans { get; set; } = new();
        /// <summary>
        /// 获取或设置移液完成计划
        /// </summary>
        public List<PipsCompletionPlan> PipsCompletionPlans { get; set; } = new();
        /// <summary>
        /// 获取或设置初始状态
        /// </summary>
        public int InitialState { get; set; }
        /// <summary>
        /// 获取或设置标记状态
        /// </summary>
        public int MarkedState { get; set; }

    }
}
