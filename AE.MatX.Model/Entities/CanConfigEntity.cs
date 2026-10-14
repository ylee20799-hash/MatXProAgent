using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    CanConfigEntity
    ///功能描述:  CAN设备配置
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// CAN设备配置
    /// </summary>
    [SugarTable("CanConfig")]
    public class CanConfigEntity
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(ColumnDescription = "设备ID", IsPrimaryKey = true)]
        public int DeviceId { get; set; }

        /// <summary>
        /// IP地址    
        /// </summary>
        [SugarColumn(ColumnDescription = "CAN类型")]
        public DefineType DefineType { get; set; }

        /// <summary>
        /// 设备索引
        /// </summary>
        [SugarColumn(ColumnDescription = "设备索引", DefaultValue = "0")]
        public uint DeviceIndex { get; set; }

        /// <summary>
        /// CAN索引
        /// </summary>
        [SugarColumn(ColumnDescription = "CAN索引", DefaultValue = "0")]
        public uint CanIndex { get; set; }

        /// <summary>
        /// CAN索引
        /// </summary>
        [SugarColumn(ColumnDescription = "CAN波特率", DefaultValue = "500")]
        public CanBaudRate CanBaudRate { get; set; }
    }
}
