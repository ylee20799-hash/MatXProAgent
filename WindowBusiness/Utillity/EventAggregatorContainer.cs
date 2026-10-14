namespace WindowBusiness.Utillity
{
    /*****************************************************************************
    ///类名称:    EventAggregatorContainer
    ///功能描述:  封装事件聚合器容器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装事件聚合器容器的数据及相关操作
    /// </summary>
    public static class EventAggregatorContainer
    {
        /// <summary>
        /// 保存实例
        /// </summary>
        public static readonly IEventAggregator Instance = new EventAggregator();
        /// <summary>
        /// 保存实例1
        /// </summary>
        public static readonly IEventAggregator Instance1 = new EventAggregator();
        /// <summary>
        /// 保存实例2
        /// </summary>
        public static readonly IEventAggregator Instance2 = new EventAggregator();
        /// <summary>
        /// 保存实例3
        /// </summary>
        public static readonly IEventAggregator Instance3 = new EventAggregator();
    }
}
