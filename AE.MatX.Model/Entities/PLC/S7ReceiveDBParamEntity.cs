using System;
using SqlSugar;
using System.Linq;
using System.Text;
using AE.MatX.Model.Enums;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AE.MatX.Model.Entities.PLC
{
    /*****************************************************************************
    ///类名称:    S7ReceiveDBParamEntity
    ///功能描述:  封装状态7接收数据库参数实体的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装状态7接收数据库参数实体的数据及相关操作
    /// </summary>
    [SugarTable("S7ReceiveDBParam")]
    public class S7ReceiveDBParamEntity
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
        /// 数据类型：1.BOOL 2.DINT
        /// </summary>
        [SugarColumn(ColumnDescription = "数据类型 1.BOOL 2.DINT")]
        public DataParamType DataType { get; set; }

        /// <summary>
        /// PLC地址
        /// </summary>
        [SugarColumn(ColumnDescription = "PLC地址", Length = 50)]
        public string Address { get; set; }

        /// <summary>
        /// 动作/状态名称
        /// </summary>
        [SugarColumn(ColumnDescription = "动作名称", IsNullable = true)]
        public ActionType ActionName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注", IsNullable = true, Length = 255)]
        public string? Remark { get; set; }
    }
    
   
}
