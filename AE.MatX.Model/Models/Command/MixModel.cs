using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    MixModel
    ///功能描述:  提供混匀模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供混匀模型的模型的数据与状态
    /// </summary>
    public class MixModel : BaseModel
    {
        /// <summary>
        /// 吸液容器
        /// </summary>
        public string LabWare { get; set; }
        /// <summary>
        /// 液体类
        /// </summary>
        public string LiquidClass { get; set; }
        /// <summary>
        /// 是否统一体积吸液
        /// </summary>
        public InputMode CurrentMode { get; set; }
        /// <summary>
        /// 吸液体积
        /// </summary>
        public IList<int> Volumes { get; set; }
        /// <summary>
        /// 获取或设置体积
        /// </summary>
        public int Volume { get; set; }
        /// <summary>
        /// 通道获取Tip
        /// </summary>
        public HashSet<int> TipChannels { get; set; }
        /// <summary>
        /// 孔的偏移
        /// </summary>
        public int WellOffset { get; set; }
        /// <summary>
        /// 选择的LabWare初始孔
        /// </summary>
        public Dictionary<int, int> SelectWell { get; set; }
        /// <summary>
        /// 润洗次数
        /// </summary>
        public int MixCount { get; set; }
    }
}
