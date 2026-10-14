using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Common.DeviceHelper;

namespace AE.MatX.Communicate.CAN.ZLG
{
    /*****************************************************************************
    ///类名称:    ZlgCanService
    ///功能描述:  提供周立功总线服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供周立功总线服务的业务服务
    /// </summary>
    public class ZlgCanService : IZlgCanDevice, IDisposable
    {
        /// <summary>
        /// 初始化周立功总线服务的新实例
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="deviceIndex">设备索引</param>
        /// <param name="canIndex">总线索引</param>
        /// <param name="canBaudRate">总线波特率速率</param>
        public ZlgCanService(DefineType type, uint deviceIndex, uint canIndex, CanBaudRate canBaudRate)
        {
            DefineType = type;
            DeviceIndex = deviceIndex;
            CanIndex = canIndex;
            Key = $"{DefineType}_{DeviceIndex}_{CanIndex}";
            zlgCan = new ZlgCanHelper(type, deviceIndex, canIndex, canBaudRate);
        }

        #region 属性
        /// <summary>
        /// 获取或设置键
        /// </summary>
        public string Key { get; }
        /// <summary>
        /// 保存锁定
        /// </summary>
        private readonly static object _lock = new();
        /// <summary>
        /// 获取或设置总线索引
        /// </summary>
        public uint CanIndex { get; }

        /// <summary>
        /// 保存周立功总线
        /// </summary>
        private ZlgCanHelper zlgCan;

        /// <summary>
        /// 保存自动任务
        /// </summary>
        private Task autoTask = null;

        /// <summary>
        /// 获取或设置设备索引
        /// </summary>
        public uint DeviceIndex { get; }

        /// <summary>
        /// 获取或设置定义类型
        /// </summary>
        public DefineType DefineType { get; }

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
        /// <summary>
        /// 获取或设置连接失败时的回调
        /// </summary>
        public ConnectFailedCallback ConnectFailedCallback { get; set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 判断通信连接是否已建立
        /// </summary>
        public bool IsConnect()
        {
            return zlgCan.GetIsConnect();
        }

        /// <summary>
        /// 建立通信连接
        /// </summary>
        public bool Connect()
        {
            try
            {
                zlgCan.ReceiveCallback += (s, args) =>
                {
                    MyLogHelper.Communication($"{s}|{args.ToHexStr()}", Key);
                    ReceiveCallback?.Invoke(s, args);
                };
                bool openAndConnect = zlgCan.OpenAndConnect();
                if (openAndConnect)
                {
                    ConnectedCallback?.Invoke(Key);
                }

                MyLogHelper.Device($"连接完成{openAndConnect}", $"{Key}");
                return openAndConnect;
            }
            catch (Exception e)
            {
                ConnectFailedCallback?.Invoke(Key, e.ToString());
                MyLogHelper.Device($"连接失败", $"{Key}", LoggerTypeEnum.Error);
                return false;
            }

        }

        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(string message, string key = "")
        {
            await Task.Run((() =>
            {
                uint.TryParse(key, out uint id);
                MyLogHelper.Communication($"{id}|{message}", Key, CommunicateLogType.Send);
                zlgCan.SendCan(id, ByteHelper.HexStrToByte(message));
            }));
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="message">消息</param>
        /// <param name="key">加密密钥</param>
        public void Send(string message, string key = "")
        {
            uint.TryParse(key, out uint id);
            MyLogHelper.Communication($"{id}|{message}", Key, CommunicateLogType.Send);
            zlgCan.SendCan(id, ByteHelper.HexStrToByte(message));
        }

        /// <summary>
        /// 异步发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public async void SendAsync(byte[] array, string key = "")
        {
            await Task.Run((() =>
              {
                  uint.TryParse(key, out uint id);
                  MyLogHelper.Communication($"{id}|{array.ToHexStr()}", Key, CommunicateLogType.Send);
                  zlgCan.SendCan(id, array);
              }));
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="array">数组</param>
        /// <param name="key">加密密钥</param>
        public void Send(byte[] array, string key = "")
        {

            uint.TryParse(key, out uint id);
            MyLogHelper.Communication($"{id}|{array.ToHexStr()}", Key, CommunicateLogType.Send);
            zlgCan.SendCan(id, array);
            Thread.Sleep(20);
        }

        /// <summary>
        /// 断开通信连接
        /// </summary>
        public void Disconnect()
        {
            zlgCan.Close();
        }

        /// <summary>
        /// 释放对象占用的资源
        /// </summary>
        public void Dispose()
        {
            cancellationToken?.Cancel();
            zlgCan?.Dispose();
            cancellationToken?.Dispose();
            autoTask?.Dispose();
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
                            ReConnect();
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
