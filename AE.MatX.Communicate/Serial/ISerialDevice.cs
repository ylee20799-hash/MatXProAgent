using System.IO.Ports;
using AE.MatX.Model.Interface;

namespace AE.MatX.Communicate.Serial
{
    /*****************************************************************************
    ///类名称:    ISerialDevice
    ///功能描述:  提供串口设备接口的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供串口设备接口的设备控制与状态
    /// </summary>
    public interface ISerialDevice : IDeviceBase
    {
        /// <summary>
        /// 串口名称
        /// </summary>
        string PortName { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        int BaudRate { get; set; }

        /// <summary>
        /// 校验位，默认为偶校验
        /// </summary>
        Parity Parity { get; set; }

        /// <summary>
        /// 停止位，默认为1位
        /// </summary>
        StopBits StopBits { get; set; }

        /// <summary>
        /// 流控制，默认为无流控制
        /// </summary>
        Handshake Handshake { get; set; }

        /// <summary>
        /// 数据位，默认为8位
        /// </summary>
        int DataBits { get; set; }

        /// <summary>
        /// 读缓冲区大小，默认为100
        /// </summary>
        int ReadBufferSize { get; set; }

        /// <summary>
        /// 接收到的字节数阈值，默认为1
        /// </summary>
        int ReceivedBytesThreshold { get; set; }

        /// <summary>
        /// 写缓冲区大小，默认为100
        /// </summary>
        int WriteBufferSize { get; set; }

        /// <summary>
        /// 缓冲区大小，默认为4
        /// </summary>
        int BufferSize { get; set; }
        /// <summary>
        /// 发送间隔，默认为100毫秒
        /// </summary>
        int SendInterval { get; set; }
    }

}
