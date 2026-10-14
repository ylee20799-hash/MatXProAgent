namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    VacuumFlashModel
    ///功能描述:  提供真空闪蒸模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供真空闪蒸模型的模型的数据与状态
    /// </summary>
    public class VacuumFlashModel : BaseModel
    {
        /// <summary>
        /// Id
        /// </summary>
        public int SelectVCDId { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public int Time { get; set; }
        /// <summary>
        /// 压力
        /// </summary>
        public int Pressure { get; set; }
        /// <summary>
        /// 温度
        /// </summary>
        public int Temperature { get; set; }
        /// <summary>
        /// 开关舱门
        /// </summary>
        public bool IsOpenDoor { get; set; }
    }
}
