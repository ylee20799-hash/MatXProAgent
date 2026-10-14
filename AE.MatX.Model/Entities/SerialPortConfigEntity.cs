using SqlSugar;

namespace AE.MatX.Model.Entities
{
    /*****************************************************************************
    ///类名称:    SerialPortConfigEntity
    ///功能描述:  串口通信表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 串口通信表
    /// </summary>
    [SugarTable("serialPortConfig")]
    public class SerialPortConfigEntity
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(ColumnDescription = "设备ID", IsPrimaryKey = true)]
        public int DeviceId { get; set; }

        /// <summary>
        /// 端口名称
        /// </summary>
        [SugarColumn(ColumnDescription = "端口名称", Length = 50, DefaultValue = "COM1")]
        public string PortName { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        [SugarColumn(ColumnDescription = "波特率", DefaultValue = "9600")]
        public int BaudRate { get; set; }

        /// <summary>
        ///标准数据位长度
        /// </summary>
        [SugarColumn(ColumnDescription = "标准数据位长度", DefaultValue = "8")]
        public int DataBits { get; set; }

        /// <summary>
        /// 标准停止位数  None = 0, One = 1, Two = 2, OnePointFive = 3
        /// </summary>
        [SugarColumn(ColumnDescription = "标准停止位数  None = 0, One = 1, Two = 2, OnePointFive = 3", DefaultValue = "1")]
        public int StopBits { get; set; }


        /// <summary>
        /// 奇偶验检位 None = 0, Odd = 1, Even = 2, Mark = 3, Space = 4
        /// </summary>
        [SugarColumn(ColumnDescription = "验检位 None = 0, Odd = 1, Even = 2, Mark = 3, Space = 4", DefaultValue = "0")]
        public int Parity { get; set; }
    }
}
