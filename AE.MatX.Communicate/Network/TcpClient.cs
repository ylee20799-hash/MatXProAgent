using AE.MatX.Model;
using AE.MatX.Utility;
using TouchSocket.Core;
using AE.MatX.Model.Enums;
using TouchSocket.Sockets;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;

namespace AE.MatX.Communicate.Network
{
    /*****************************************************************************
    ///类名称:    TcpClient
    ///功能描述:  封装传输控制协议客户端的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装传输控制协议客户端的数据及相关操作
    /// </summary>
    public class TcpClient : ITcpBase
    {
        /// <summary>
        /// 初始化传输控制协议客户端的新实例
        /// </summary>
        /// <param name="ip">网络地址</param>
        /// <param name="port">端口</param>
        public TcpClient(string ip, int port)
        {
            IP = ip;
            Port = port;
            Key = $"{IP}:{Port}";
            _client = new TouchSocket.Sockets.TcpClient();
        }

        #region 属性

        /// <summary>
        /// 保存端口
        /// </summary>
        private int Port;

        /// <summary>
        /// 保存参数接口
        /// </summary>
        private string IP;

        /// <summary>
        /// 获取或设置连接失败时的回调
        /// </summary>
        public ConnectFailedCallback ConnectFailedCallback { get; set; }
        /// <summary>
        /// 获取或设置键
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// 保存自动任务
        /// </summary>
        private Task autoTask = null;

        /// <summary>
        /// 保存客户端
        /// </summary>
        private TouchSocket.Sockets.TcpClient _client;

        /// <summary>
        /// 获取或设置连接关闭时的回调
        /// </summary>
        public ClosedCallback ClosedCallback { get; set; }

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

        #endregion

        #region 辅助函数

        /// <summary>
        /// 建立通信连接
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (_client.Online == false)
                {
                    _client.Received = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            byte[] bytes = args.ByteBlock.Memory.ToArray();
                            ReceiveCallback?.Invoke($"{client.IP}:{client.Port}", bytes);
                            MyLogHelper.Communication($"{client.IP}:{client.Port}|{bytes.ToHexStr()}", Key);
                            
                        }));
                    };
                    _client.Connected = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            ConnectedCallback?.Invoke($"{client.IP}:{client.Port}");
                        }));
                    };
                    _client.Closed = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            ClosedCallback?.Invoke($"{client.IP}:{client.Port}");
                        }));
                    };
                    _client.Setup(new TouchSocketConfig() //载入配置     
                        .SetListenIPHosts(new IPHost[] { new IPHost($"tcp://{IP}:{Port}") })
                        .ConfigurePlugins(a =>
                        {
                            //a.Add();//此处可以添加插件
                        }));
                    _client.Connect(new IPHost($"tcp://{IP}:{Port}"));

                }
                MyLogHelper.Device($"连接完成{_client.Online}", $"{Key}");
                return _client.Online;
            }
            catch (Exception e)
            {
                ConnectFailedCallback?.Invoke(Key, e.ToString());
                MyLogHelper.Device($"连接失败", $"{Key}", LoggerTypeEnum.Error);
                return false;
            }


        }

        /// <summary>
        /// 判断通信连接是否已建立
        /// </summary>
        public bool IsConnect()
        {
            if (_client == null || _client.DisposedValue)
            {
                return false;
            }
            return _client.Online;
        }
        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(string message, string key = "")
        {
            MyLogHelper.Communication($"{message}", Key, CommunicateLogType.Send);
            await _client.SendAsync(message);
        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public void Send(string message, string key = "")
        {
            MyLogHelper.Communication($"{message}", Key, CommunicateLogType.Send);
            _client.Send(message);
        }
        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(byte[] array, string key = "")
        {
            MyLogHelper.Communication($"{array.ToHexStr()}", Key, CommunicateLogType.Send);
            await _client.SendAsync(new ReadOnlyMemory<byte>(array));
        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public void Send(byte[] array, string key = "")
        {
            MyLogHelper.Communication($"{array.ToHexStr()}", Key, CommunicateLogType.Send);
            _client.Send(new ReadOnlyMemory<byte>(array));
        }
        /// <summary>
        /// 断开通信连接
        /// </summary>
        public void Disconnect()
        {
            _client.Close();
            AutoReConnectStop();
        }
        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            _client.Dispose();
            AutoReConnectStop();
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
                            _client.Dispose();
                            _client = new TouchSocket.Sockets.TcpClient();
                            Connect();
                            if (IsConnect()) tcpAutoConnectInfo.Callback?.Invoke($"{Key}");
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
        /// 重新建立通信连接
        /// </summary>
        public void ReConnect()
        {
            Disconnect();
            Connect();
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

        #endregion

    }
}
