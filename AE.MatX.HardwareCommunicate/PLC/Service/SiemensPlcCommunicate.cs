using Dm;
using System;
using System.Linq;
using System.Text;
using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using System.Threading.Tasks;
using AE.MatX.Model.Interface;
using System.Collections.Generic;
using System.Collections.Concurrent;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.HardwareCommunicate.PLC.Models;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardwareCommunicate.PLC.Service
{
    /*****************************************************************************
    ///类名称:    SiemensPlcCommunicate
    ///功能描述:  提供西门子可编程控制器通信的通信操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子可编程控制器通信的通信操作
    /// </summary>
    public class SiemensPlcCommunicate : ISiemensPlcCommunicate
    {
        /// <summary>
        /// 获取或设置可编程控制器设备
        /// </summary>
        public IDeviceBase PlcDevice { get; set; }
        /// <summary>
        /// 获取或设置最小间隔
        /// </summary>
        public int MinInterval { get; set; } = 100;
        /// <summary>
        /// 获取或设置接收应答
        /// </summary>
        public Action<PlcMessage> ReceiveAck { get; set; }
        /// <summary>
        /// 获取或设置末项发送时间
        /// </summary>
        public DateTime LastSendTime { get; set; } = DateTime.MinValue;
        /// <summary>
        /// 保存同步锁
        /// </summary>
        protected readonly object locker = new object();
        /// <summary>
        /// 保存同步锁接收
        /// </summary>
        protected readonly object lockerReceive = new object();
        /// <summary>
        /// 初始化西门子可编程控制器通信的新实例
        /// </summary>
        public SiemensPlcCommunicate()
        {
            DeviceInit();
        }

        /// <summary>
        /// 设备初始化
        /// </summary>
        protected virtual void DeviceInit()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.PlcTcp);
            if (result.IsSuccessful)
            {
                PlcDevice = result.Data.FirstOrDefault();
            }
            if (PlcDevice is not null)
            {
                PlcDevice.ReceiveCallback = ReceiveCallback;
                PlcDevice.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"PlcTcp|{key}", LoggerTypeEnum.Error);
                };
                //PlcDevice.Connect();
            }
        }
        /// <summary>
        /// 接收数据时的回调
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="data">数据</param>
        protected virtual void ReceiveCallback(string key, byte[] data)
        {
            try
            {
                lock (lockerReceive)
                {
                    PlcMessage plcMessage = new PlcMessage()
                    {
                        DataBytes = data
                    };
                    MyLogHelper.Plc($"{key}:{data.ToHexStr()}");
                    ReceiveAck?.Invoke(plcMessage);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="plcMessage">可编程控制器消息</param>
        public MethodResult<bool> Send(PlcMessage plcMessage)
        {
            try
            {
                lock (locker)
                {
                    DateTime minTime = DateTime.Now.AddMilliseconds(-MinInterval);
                    if (LastSendTime > minTime)
                    {
                        double difference = (LastSendTime - minTime).TotalMilliseconds;
                        if (difference > MinInterval)
                        {
                            difference = MinInterval;
                        }
                        Thread.Sleep((int)difference);
                    }
                    PlcDevice?.Send(plcMessage.DataBytes);
                    LastSendTime = DateTime.Now;
                    MyLogHelper.Plc($"{plcMessage.DataBytes.ToHexStr()}", CommunicateLogType.Send);
                    return MethodResult<bool>.Success(true);
                }
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
            }
        }

        /// <summary>
        /// 发送包含应答异步
        /// </summary>
        /// <param name="plcMessage">可编程控制器消息</param>
        /// <param name="ackMsg">应答消息</param>
        /// <param name="timeout">超时时间</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        public async Task<MethodResult<bool>> SendWithAckAsync(
            PlcMessage plcMessage,
            byte[] ackMsg,
            int timeout = 10000,
            CancellationToken cancellationToken = default)
        {
            bool isSuccess = false;
            void Handler(PlcMessage msg)
            {
                if (msg?.DataBytes?.ToHexStr() == ackMsg.ToHexStr())
                {
                    isSuccess = true;
                }
            }
            try
            {
                ReceiveAck += Handler;
                Send(plcMessage);
                int i = 0;
                while (i <= timeout)
                {
                    Thread.Sleep(50);
                    i += 50;
                    if (isSuccess)
                    {
                        ReceiveAck -= Handler;
                        return MethodResult<bool>.Success(true);
                    } 
                }
                ReceiveAck -= Handler;
                return MethodResult<bool>.Fail("Ack接收超时或错误");
            }
            finally
            {
                ReceiveAck -= Handler;
            }
        }
        /// <summary>
        /// 发送包含应答异步
        /// </summary>
        /// <param name="plcMessage">可编程控制器消息</param>
        /// <param name="timeout">超时时间</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        public async Task<MethodResult<bool>> SendWithAckAsync(PlcMessage plcMessage, int timeout = 1000,
            CancellationToken cancellationToken = default)
        {
            return await SendWithAckAsync(plcMessage, plcMessage.DataBytes, timeout, cancellationToken);
        }
        /// <summary>
        /// 填充位右侧
        /// </summary>
        /// <param name="input">输入</param>
        /// <param name="length">长度</param>
        public byte[] PadRight(byte[] input, int length)
        {
            if (input == null)
                return new byte[length];

            if (input.Length >= length)
                return input;

            byte[] result = new byte[length];
            Array.Copy(input, 0, result, 0, input.Length);
            return result;
        }
    }
}
