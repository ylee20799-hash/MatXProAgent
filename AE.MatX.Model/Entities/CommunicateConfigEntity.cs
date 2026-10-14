using SqlSugar;
using AE.MatX.Model.Enums;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    CommunicateConfigEntity
    ///功能描述:  网络通信表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 网络通信表
    /// </summary>
    [SugarTable("CommunicateConfig")]
    public class CommunicateConfigEntity
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(ColumnDescription = "设备ID", IsPrimaryKey = true)]
        public int DeviceId { get; set; }

        /// <summary>
        /// IP地址    
        /// </summary>
        [SugarColumn(ColumnDescription = "IP地址", Length = 50)]
        public string IP { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        [SugarColumn(ColumnDescription = "端口号")]
        public int Port { get; set; }

        /// <summary>
        ///  类型：1：服务端 2：客户端
        /// </summary>
        [SugarColumn(ColumnDescription = "类型：1：服务端 2：客户端")]
        public CommunicateType CommunicateType { get; set; }
    }
}
