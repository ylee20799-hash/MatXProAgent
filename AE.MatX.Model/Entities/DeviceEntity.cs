using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    DeviceEntity
    ///功能描述:  设备表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 设备表
    /// </summary>
    [SugarTable("device")]
    public class DeviceEntity : BaseEntity
    {
        /// <summary>
        /// 设备类型
        /// </summary>
        [SugarColumn(ColumnDescription = "设备类型")]
        public DeviceType Type { get; set; }

        /// <summary>
        /// 连接类型 1：tcp；2：串口；3：CAN,4: Plc 
        /// </summary>
        [SugarColumn(ColumnDescription = "连接类型 1：tcp；2：串口；3：CAN,4: Plc")]
        public int ConnectionType { get; set; }

        /// <summary>
        /// 设备索引，用于相同类型多个设备的排序
        /// </summary>
        [SugarColumn(ColumnDescription = "设备索引，用于相同类型多个设备的排序", DefaultValue = "0")]
        public int Index { get; set; }
    }
}
