using System;
using System.Linq;
using System.Text;
using AE.MatX.Model.Models;
using System.Threading.Tasks;
using AE.MatX.Model.Interface;
using System.Collections.Generic;
using System.Collections.Concurrent;
using AE.MatX.HardwareCommunicate.PLC.Models;

namespace AE.MatX.HardwareCommunicate.PLC.Interfaces
{
    /*****************************************************************************
    ///类名称:    ISiemensPlcCommunicate
    ///功能描述:  提供西门子可编程控制器通信接口的通信操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子可编程控制器通信接口的通信操作
    /// </summary>
    public interface ISiemensPlcCommunicate
    {
        
        /// <summary>
        /// 获取或设置PLC设备基础接口实例
        /// </summary>
        protected IDeviceBase PlcDevice { get; set; }
        /// <summary>
        /// 获取或设置最小间隔
        /// </summary>
        protected int MinInterval { get; set; }

        /// <summary>
        /// 获取或设置接收确认消息的回调函数
        /// </summary>
        protected Action<PlcMessage> ReceiveAck { get; set; }
        /// <summary>
        /// 获取或设置末项发送时间
        /// </summary>
        protected DateTime LastSendTime { get; set; }

        /// <summary>
        /// 发送PLC消息
        /// </summary>
        /// <param name="plcMessage">要发送的PLC消息对象</param>
        /// <returns>方法执行结果，包含布尔类型的成功状态</returns>
        public MethodResult<bool> Send(PlcMessage plcMessage);

        /// <summary>
        /// 异步发送PLC消息并等待确认回复
        /// </summary>
        /// <param name="plcMessage">要发送的PLC消息对象</param>
        /// <param name="ackMsg">期望的确认消息内容</param>
        /// <param name="timeout">超时时间，单位毫秒，默认1000ms</param>
        /// <param name="cancellationToken">取消令牌，用于取消异步操作</param>
        /// <returns>异步方法执行结果，包含布尔类型的成功状态</returns>
        public Task<MethodResult<bool>> SendWithAckAsync(
            PlcMessage plcMessage,
            byte[] ackMsg,
            int timeout = 1000,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 异步发送PLC消息并等待确认回复
        /// </summary>
        /// <param name="plcMessage">要发送的PLC消息对象</param>
        /// <param name="timeout">超时时间，单位毫秒，默认1000ms</param>
        /// <param name="cancellationToken">取消令牌，用于取消异步操作</param>
        /// <returns>方法执行结果，包含布尔类型的成功状态</returns>
        public Task<MethodResult<bool>> SendWithAckAsync(
            PlcMessage plcMessage,
            int timeout = 1000,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// 填充位右侧
        /// </summary>
        /// <param name="input">输入</param>
        /// <param name="length">长度</param>
        byte[] PadRight(byte[] input,int length);
    }
}
