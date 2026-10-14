using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Models
{
    /*****************************************************************************
    ///类名称:    MessageModel
    ///功能描述:  提供消息模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供消息模型的模型的数据与状态
    /// </summary>
    public class MessageModel
    {
        /// <summary>
        /// 获取或设置内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 获取或设置消息等级
        /// </summary>
        public LoggerTypeEnum MessageLevel { get; set; }
    }
}
