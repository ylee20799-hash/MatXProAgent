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
    ///类名称:    TcpServer
    ///功能描述:  封装传输控制协议服务器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装传输控制协议服务器的数据及相关操作
    /// </summary>
    public class TcpServer : ITcpBase
    {
        /// <summary>
        /// 初始化传输控制协议服务器的新实例
        /// </summary>
        /// <param name="ip">网络地址</param>
        /// <param name="port">端口</param>
        public TcpServer(string ip, int port)
        {
            IP = ip;
            Port = port;
            Key = $"{IP}:{Port}";
            _server = new TouchSocket.Sockets.TcpService();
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
        /// 保存服务器
        /// </summary>
        private TcpService _server;

        /// <summary>
        /// 保存自动任务
        /// </summary>
        private Task autoTask = null;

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
                if (_server.ServerState != ServerState.Running)
                {
                    _server.Received = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            byte[] bytes = args.ByteBlock.Memory.ToArray();
                            MyLogHelper.Communication($"{client.IP}:{client.Port}|{bytes.ToHexStr()}", Key);
                            ReceiveCallback?.Invoke($"{client.IP}:{client.Port}", bytes);
                        }));
                    };
                    _server.Connected = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            ConnectedCallback?.Invoke($"{client.IP}:{client.Port}");
                        }));
                    };
                    _server.Closed = (client, args) =>
                    {
                        return Task.Run((() =>
                        {
                            ClosedCallback?.Invoke($"{client.IP}:{client.Port}");
                        }));
                    };
                    _server.Setup(new TouchSocketConfig() //载入配置     
                        .SetListenIPHosts(new IPHost[] { new IPHost($"tcp://{IP}:{Port}") })
                        .ConfigurePlugins(a =>
                        {
                            //a.Add();//此处可以添加插件
                        }));
                    _server.StartAsync(new IPHost($"tcp://{IP}:{Port}")).Wait();
                    Task.Delay(2000).Wait();
                    //_server.Start(new IPHost($"tcp://{IP}:{Port}"));
                }
            }
            catch (Exception e)
            {
                ConnectFailedCallback?.Invoke(Key, e.ToString());
                MyLogHelper.Device($"连接失败", $"{Key}", LoggerTypeEnum.Error);
                return false;
            }

            var b = _server.ServerState == ServerState.Running;
            MyLogHelper.Device($"连接完成{b}", $"{Key}");
            return b;
        }

        /// <summary>
        /// 判断通信连接是否已建立
        /// </summary>
        public bool IsConnect()
        {
            if (_server == null) return false;
            return _server.ServerState == ServerState.Running;
        }

        /// <summary>
        /// 获取连接编号
        /// </summary>
        public int GetConnectNumber()
        {
            return _server.Clients.Count;
        }

        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(string message, string key = "")
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                foreach (var client in _server.Clients)
                {
                    MyLogHelper.Communication($"{client.IP}:{client.Port}|{message}", Key, CommunicateLogType.Send);
                    await client.SendAsync(message);
                }
            }
            else
            {
                var tcpSessionClient = _server.Clients.FirstOrDefault(c => $"{c.IP}:{c.Port}" == key);
                MyLogHelper.Communication($"Radio|{message}", Key, CommunicateLogType.Send);
                tcpSessionClient?.SendAsync(message);
            }

        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public void Send(string message, string key = "")
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                foreach (var client in _server.Clients)
                {
                    MyLogHelper.Communication($"{client.IP}:{client.Port}|{message}", Key, CommunicateLogType.Send);
                    client.Send(message);
                }
            }
            else
            {
                var tcpSessionClient = _server.Clients.FirstOrDefault(c => $"{c.IP}:{c.Port}" == key);
                MyLogHelper.Communication($"Radio|{message}", Key, CommunicateLogType.Send);
                tcpSessionClient?.Send(message);
            }

        }
        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(byte[] array, string key = "")
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                foreach (var client in _server.Clients)
                {
                    MyLogHelper.Communication($"{client.IP}:{client.Port}|{array.ToHexStr()}", Key, CommunicateLogType.Send);
                    await client.SendAsync(new ReadOnlyMemory<byte>(array));
                }

            }
            else
            {
                var tcpSessionClient = _server.Clients.FirstOrDefault(c => $"{c.IP}:{c.Port}" == key);
                MyLogHelper.Communication($"Radio|{array.ToHexStr()}", Key, CommunicateLogType.Send);
                await tcpSessionClient.SendAsync(new ReadOnlyMemory<byte>(array));
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public void Send(byte[] array, string key = "")
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                foreach (var client in _server.Clients)
                {
                    MyLogHelper.Communication($"{client.IP}:{client.Port}|{array.ToHexStr()}", Key, CommunicateLogType.Send);
                    client.Send(new ReadOnlyMemory<byte>(array));
                }
            }
            else
            {
                var tcpSessionClient = _server.Clients.FirstOrDefault(c => $"{c.IP}:{c.Port}" == key);
                MyLogHelper.Communication($"Radio|{array.ToHexStr()}", Key, CommunicateLogType.Send);
                tcpSessionClient.Send(new ReadOnlyMemory<byte>(array));
            }
        }

        /// <summary>
        /// 断开通信连接
        /// </summary>
        public void Disconnect()
        {
            _server.Stop();
            AutoReConnectStop();
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            _server.Dispose();
            AutoReConnectStop();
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
                            _server.Dispose();
                            _server = new TouchSocket.Sockets.TcpService();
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

        #endregion

    }
}
