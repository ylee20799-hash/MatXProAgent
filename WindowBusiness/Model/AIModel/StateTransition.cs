namespace WindowBusiness.Model.AIModel
{
    /*****************************************************************************
    ///类名称:    StateTransition
    ///功能描述:  封装状态状态转换的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装状态状态转换的数据及相关操作
    /// </summary>
    public class StateTransition
    {
        /// <summary>
        /// 获取或设置当前状态
        /// </summary>
        public int CurrentState { get; set; }
        /// <summary>
        /// 获取或设置原始状态
        /// </summary>
        public int OriginalState { get; set; }
        /// <summary>
        /// 获取或设置事件
        /// </summary>
        public string Event { get; set; }
        /// <summary>
        /// 获取或设置下一项状态
        /// </summary>
        public int NextState { get; set; }
    }
}
