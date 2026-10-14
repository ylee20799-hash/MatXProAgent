using WindowBusiness.Enums;

namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    GetTipsModel
    ///功能描述:  提供获取吸头模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供获取吸头模型的模型的数据与状态
    /// </summary>
    public class GetTipsModel : BaseModel
    {

        /// <summary>
        /// 通道获取Tip
        /// </summary>
        public HashSet<int> SelectTips { get; set; }

        /// <summary>
        /// 获取Tip类型
        /// </summary>
        public TipTypeEnum TipType { get; set; }

        /// <summary>
        /// 获取或设置吸头类型标识
        /// </summary>
        public ShareProperty TipTypeId { get; set; }
    }
}
