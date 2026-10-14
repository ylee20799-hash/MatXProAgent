using AE.MatX.Model.Entities.DeviceSettingEntites.LiquidClassEntites;

namespace AE.MatX.Common.DataCenter
{
    /*****************************************************************************
    ///类名称:    LiquidClassContext
    ///功能描述:  封装液体类别上下文的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装液体类别上下文的数据及相关操作
    /// </summary>
    public class LiquidClassContext
    {

        /// <summary>
        /// 液体类集合
        /// </summary>
        public List<LiquidEntity> LiquidClass { get; set; } = new List<LiquidEntity>();

        /// <summary>
        /// 液体系数配置集合
        /// </summary>
        public List<LiquidCoefficientEntity> LiquidCoefficient { get; set; } = new List<LiquidCoefficientEntity>();

        /// <summary>
        /// 液体吸液配置集合
        /// </summary>
        public List<AspirationConfigEntity> AspirationConfig { get; set; } = new List<AspirationConfigEntity>();

        /// <summary>
        /// 液体分液配置集合
        /// </summary>
        public List<DispenseConfigEntity> DispenseConfig { get; set; } = new List<DispenseConfigEntity>();

    }
}
