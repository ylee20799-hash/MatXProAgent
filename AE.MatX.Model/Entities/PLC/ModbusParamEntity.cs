using System;
using SqlSugar;
using System.Linq;
using System.Text;
using AE.MatX.Model.Enums;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AE.MatX.Model.Entities.PLC
{    /// <summary>
    /*****************************************************************************
    ///类名称:    ModbusParamEntity
    ///功能描述:  CAN设备配置
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// CAN设备配置
    /// </summary>
    [SugarTable("ModbusParam")]
    public class ModbusParamEntity
    {

        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(ColumnDescription = "设备ID")]
        public int DeviceId { get; set; }
        /// <summary>
        /// 设备类型 1can 2普通设备
        /// </summary>
        [SugarColumn(ColumnDescription = "设备类型 1.can 2.普通设备")]
        public DeviceParamType DeviceType { get; set; }

        /// <summary>
        /// 寄存器地址    
        /// </summary>
        [SugarColumn(ColumnDescription = "寄存器地址")]
        public int RegisterAddress{ get; set; }

        /// <summary>
        /// 参数key    
        /// </summary>
        [SugarColumn(ColumnDescription = "参数key", Length = 50)]
        public string Key { get; set; }

        /// <summary>
        /// 保存或提供备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注", IsNullable = true, Length = 255)]
        public string? Remark { get; set; }
    }

    /*****************************************************************************
    ///类名称:    DeviceParamType
    ///功能描述:  定义设备参数类型的可选取值
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 定义设备参数类型的可选取值
    /// </summary>
    public enum DeviceParamType
    {
        /// <summary>
        /// 表示总线选项
        /// </summary>
        Can = 1,
        /// <summary>
        /// 表示设备选项
        /// </summary>
        Device = 2
    }
}
