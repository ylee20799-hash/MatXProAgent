namespace AE.MatX.Model.Models.Command
{
    /*****************************************************************************
    ///类名称:    VacuumPumpModel
    ///功能描述:  提供真空泵模型的模型的数据与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供真空泵模型的模型的数据与状态
    /// </summary>
    public class VacuumPumpModel : BaseModel
    {
        /// <summary>
        /// 吸泵ID
        /// </summary>
        public int SelectVacuumPumpId { get; set; }

        /// <summary>
        /// 开关
        /// </summary>
        public bool IsOpen { get; set; }
    }
}
