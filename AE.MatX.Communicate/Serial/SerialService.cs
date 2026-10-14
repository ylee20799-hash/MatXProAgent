using AE.MatX.Model;
using AE.MatX.Utility;
using System.IO.Ports;
using TouchSocket.Core;
using AE.MatX.Model.Enums;
using TouchSocket.Sockets;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using TouchSocket.SerialPorts;

namespace AE.MatX.Communicate.Serial
{
    /*****************************************************************************
    ///类名称:    SerialService
    ///功能描述:  提供串口服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供串口服务的业务服务
    /// </summary>
    public class SerialService : ISerialDevice
    {
        /// <summary>
        /// 保存自动任务
        /// </summary>
        private Task autoTask = null;

        /// <summary>
        /// 获取或设置连接关闭时的回调
        /// </summary>
        public ClosedCallback ClosedCallback { get; set; }
        /// <summary>
        /// 获取或设置连接失败时的回调
        /// </summary>
        public ConnectFailedCallback ConnectFailedCallback { get; set; }

        /// <summary>
        /// 获取或设置接收数据时的回调
        /// </summary>
        public ReceiveCallback ReceiveCallback { get; set; }

        /// <summary>
        /// 获取或设置连接成功时的回调
        /// </summary>
        public ConnectedCallback ConnectedCallback { get; set; }

        /// <summary>
        /// 保存用于请求取消执行的令牌
        /// </summary>
        private CancellationTokenSource cancellationToken = null;

        /// <summary>
        /// 串口名称
        /// </summary>
        public string PortName { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate { get; set; }

        /// <summary>
        /// 校验位，默认为偶校验
        /// </summary>
        public Parity Parity { get; set; } = Parity.Even;

        /// <summary>
        /// 停止位，默认为1位
        /// </summary>
        public StopBits StopBits { get; set; } = StopBits.One;

        /// <summary>
        /// 流控制，默认为无流控制
        /// </summary>
        public Handshake Handshake { get; set; } = Handshake.None;

        /// <summary>
        /// 数据位，默认为8位
        /// </summary>
        public int DataBits { get; set; } = 8;

        /// <summary>
        /// 读缓冲区大小，默认为100
        /// </summary>
        public int ReadBufferSize { get; set; } = 100;

        /// <summary>
        /// 接收到的字节数阈值，默认为1
        /// </summary>
        public int ReceivedBytesThreshold { get; set; } = 1;

        /// <summary>
        /// 写缓冲区大小，默认为100
        /// </summary>
        public int WriteBufferSize { get; set; } = 100;

        /// <summary>
        /// 缓冲区大小，默认为4
        /// </summary>
        public int BufferSize { get; set; } = 4;

        /// <summary>
        /// 发送间隔，默认为100毫秒
        /// </summary>
        public int SendInterval { get; set; } = 100;

        /// <summary>
        /// 保存串口端口
        /// </summary>
        private SerialPortClient serialPort;

        /// <summary>
        /// 初始化串口服务的新实例
        /// </summary>
        /// <param name="portName">端口名称</param>
        /// <param name="baudRate">波特率速率</param>
        /// <param name="parity">串口奇偶校验</param>
        /// <param name="stopBits">停止位</param>
        /// <param name="handshake">握手</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="readBufferSize">读取缓冲区大小</param>
        /// <param name="receivedBytesThreshold">已接收字节阈值</param>
        /// <param name="writeBufferSize">写入缓冲区大小</param>
        /// <param name="bufferSize">缓冲区大小</param>
        /// <param name="sendInterval">发送间隔</param>
        public SerialService(string portName,
                             int baudRate,
                             Parity parity = Parity.Even,
                             StopBits stopBits = StopBits.One,
                             Handshake handshake = Handshake.None,
                             int dataBits = 8,
                             int readBufferSize = 100,
                             int receivedBytesThreshold = 1,
                             int writeBufferSize = 100,
                             int bufferSize = 4,
                             int sendInterval = 100)
        {
            Key = portName;
            Parity = parity;
            PortName = portName;
            BaudRate = baudRate;
            StopBits = stopBits;
            DataBits = dataBits;
            Handshake = handshake;
            BufferSize = bufferSize;
            SendInterval = sendInterval;
            ReadBufferSize = readBufferSize;
            WriteBufferSize = writeBufferSize;
            ReceivedBytesThreshold = receivedBytesThreshold;
            serialPort = new SerialPortClient();
        }

        /// <summary>
        /// 获取或设置键
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// 判断通信连接是否已建立
        /// </summary>
        public bool IsConnect()
        {
            if (serialPort == null) return false;
            return serialPort.Online;
        }

        /// <summary>
        /// 建立通信连接
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (serialPort.Online == false)
                {
                    serialPort.Connected = async (serialPort, e) =>
                    {
                        await Task.Run((() =>
                        {
                            ConnectedCallback?.BeginInvoke(serialPort.MainSerialPort.PortName, null, null);
                        }));

                    };//成功连接到端口
                    serialPort.Closed = async (serialPort, e) =>
                    {
                        await Task.Run((() =>
                        {
                            ClosedCallback?.BeginInvoke(serialPort.MainSerialPort.PortName, null, null);
                        }));
                    };//从端口断开连接，当连接不成功时不会触发
                    serialPort.Received = async (c, e) =>
                    {
                        await Task.Run((() =>
                        {
                            byte[] bytes = e.ByteBlock.Span.ToArray();
                            MyLogHelper.Communication(bytes.ToHexStr(), c.MainSerialPort.PortName);
                            ReceiveCallback?.Invoke(c.MainSerialPort.PortName, bytes);
                        }));
                    };

                    serialPort.SetupAsync(new TouchSocketConfig()
                        .SetSerialPortOption(new SerialPortOption()
                        {
                            BaudRate = BaudRate,//波特率
                            DataBits = DataBits,//数据位
                            Parity = Parity,//校验位
                            PortName = PortName,//COM
                            StopBits = StopBits//停止位
                        })
                        .SetSerialDataHandlingAdapter(() => new PeriodPackageAdapter() { CacheTimeout = TimeSpan.FromMilliseconds(100) })
                      );

                    var t = serialPort.ConnectAsync();
                    Task.WaitAll(t);
                    MyLogHelper.Device($"连接完成{t}", $"{Key}");
                }
            }
            catch (Exception e)
            {
                ConnectFailedCallback?.Invoke(Key, e.ToString());
                MyLogHelper.Device($"连接失败", $"{Key}", LoggerTypeEnum.Error);
                return false;
            }
            return serialPort.Online;
        }

        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(string message, string key = "")
        {
            MyLogHelper.Communication($"{message}", Key, CommunicateLogType.Send);
            if (key.ToLower() == "hex")
            {
                await serialPort.SendAsync(ByteHelper.HexStrToByte(message));
            }
            else
            {
                await serialPort.SendAsync(message);
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public void Send(string message, string key = "")
        {
            MyLogHelper.Communication($"{message}", Key, CommunicateLogType.Send);
            if (key.ToLower() == "hex")
            {
                serialPort?.Send(ByteHelper.HexStrToByte(message));
            }
            else
            {
                serialPort?.Send(message);
            }
        }

        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(byte[] array, string key = "")
        {
            MyLogHelper.Communication($"{array.ToHexStr()}", Key, CommunicateLogType.Send);
            await serialPort?.SendAsync(array)!;
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public void Send(byte[] array, string key = "")
        {
            MyLogHelper.Communication($"{array.ToHexStr()}", Key, CommunicateLogType.Send);
            serialPort?.Send(array);
        }

        /// <summary>
        /// 断开通信连接
        /// </summary>
        public void Disconnect()
        {
            if (serialPort != null && serialPort.Online)
            {
                var t = serialPort.CloseAsync();
                Task.WaitAll(t);
            }
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            Disconnect();
            serialPort?.Dispose();
        }

        /// <summary>
        /// 重新建立通信连接
        /// </summary>
        public void ReConnect()
        {
            Disconnect();
            Connect();
        }
        /// <summary>
        /// 自动重新建立通信连接
        /// </summary>
        /// <param name="connectSucceedHandle">连接成功句柄</param>
        /// <param name="cancellationToken">用于请求取消执行的令牌</param>
        private async Task AutoReConnect(object connectSucceedHandle, CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (connectSucceedHandle is DeviceAutoConnectInfo tcpAutoConnectInfo)
                {
                    try
                    {
                        if (!IsConnect())
                        {
                            MyLogHelper.Device($"自动重连开始", $"{Key}");
                            Dispose();
                            serialPort = new SerialPortClient();
                            Connect();
                            tcpAutoConnectInfo.Callback?.Invoke($"{Key}");
                        }
                    }
                    catch
                    {

                    }
                    await Task.Delay(tcpAutoConnectInfo.Sleep);
                }
            }
        }

        /// <summary>
        /// 启动自动重连任务
        /// </summary>
        /// <param name="sleep">休眠</param>
        /// <param name="connectSucceedHandle">连接成功句柄</param>
        public void AutoReConnectStart(int sleep, Action<string> connectSucceedHandle)
        {
            if (cancellationToken == null)
            {
                cancellationToken = new CancellationTokenSource();
            }
            if (autoTask == null)
            {
                DeviceAutoConnectInfo tcp = new DeviceAutoConnectInfo();
                tcp.Sleep = sleep;
                tcp.Callback = connectSucceedHandle;
                autoTask = AutoReConnect(tcp, cancellationToken.Token);
            }
        }

        /// <summary>
        /// 停止自动重连任务
        /// </summary>
        public async void AutoReConnectStop()
        {
            if (cancellationToken != null)
            {
                cancellationToken.Cancel();
                await autoTask;
                cancellationToken = null;
                autoTask = null;
            }
        }

    }
}
