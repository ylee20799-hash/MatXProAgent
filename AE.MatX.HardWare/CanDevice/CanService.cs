using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using System.Collections.Concurrent;

namespace AE.MatX.HardWare.CanDevice
{
    /*****************************************************************************
    ///类名称:    CanService
    ///功能描述:  提供总线服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供总线服务的业务服务
    /// </summary>
    internal class CanService
    {
        /// <summary>
        /// 初始化总线服务的新实例
        /// </summary>
        private CanService()
        {
            Initialization();
        }

        #region 属性

        /// <summary>
        /// 保存实例
        /// </summary>
        internal static CanService Instance;

        /// <summary>
        /// 获取或设置总线设备
        /// </summary>
        internal IDeviceBase CanDevice { get; private set; }

        /// <summary>
        /// 保存总线接收列表
        /// </summary>
        private ConcurrentDictionary<DateTime, CanReceiveInfo> CanReceiveList = new();
        //private SortedList<DateTime, CanReceiveInfo> CanReceiveList = new(new CanReceiveInfo());
        #endregion

        #region 辅助函数

        /// <summary>
        /// 初始化
        /// </summary>
        internal static void Init()
        {
            if (Instance == null)
            {
                Instance = new CanService();
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        private void Initialization()
        {
            try
            {
                MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.ZlgCan);
                if (result.IsSuccessful)
                {
                    CanDevice = result.Data.FirstOrDefault();
                }
                if (CanDevice is not null)
                {
                    CanDevice.ReceiveCallback = ReceiveCallback;
                    CanDevice.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"CAN|{key}", LoggerTypeEnum.Error);
                    };
                    CanDevice.Connect();
                }
            }
            catch (Exception e)
            {
                //TODO:连接失败处理
            }
        }

        /// <summary>
        /// 接收数据时的回调
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="data">数据</param>
        private void ReceiveCallback(string key, byte[] data)
        {
            var receiveInfo = new CanReceiveInfo()
            {
                HexKey = key,
                Data = data,
                CreateTime = DateTime.Now
            };
            CanReceiveList.TryAdd(DateTime.Now, receiveInfo);
        }

        /// <summary>
        /// 根据十六进制的key获取接收到的指令
        /// </summary>
        /// <param name="hexKey"></param>
        /// <param name="maxSleep"></param>
        /// <returns></returns>

        public byte[]? GetReceive(string hexKey, int maxSleep = 500)
        {
            int sleep = 0;
            while (maxSleep > sleep)
            {
                CleanExpiredItems();

                var match = CanReceiveList
                    .FirstOrDefault(info => info.Value != null && info.Value.HexKey == hexKey);

                if (!match.Equals(default(KeyValuePair<DateTime, CanReceiveInfo>)))
                {
                    // 移除并返回匹配项
                    CanReceiveList.TryRemove(match.Key, out _);
                    return match.Value.Data;
                }

                sleep += 10; // 减少等待间隔
                Thread.Sleep(10);
            }
            return null;
        }

        /// <summary>
        /// 清理过期项
        /// </summary>
        private void CleanExpiredItems()
        {
            var expirationTime = DateTime.Now.AddSeconds(-60);
            var expiredKeys = CanReceiveList
                .Where(kv => kv.Key < expirationTime)
                .Select(kv => kv.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                CanReceiveList.TryRemove(key, out _);
            }
        }

        #endregion

    }

    /*****************************************************************************
    ///类名称:    CanReceiveInfo
    ///功能描述:  封装总线接收信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线接收信息的数据及相关操作
    /// </summary>
    class CanReceiveInfo : IComparer<DateTime>
    {
        /// <summary>
        /// 获取或设置数据
        /// </summary>
        public byte[] Data { get; set; }
        /// <summary>
        /// 获取或设置十六进制键
        /// </summary>
        public string HexKey { get; set; }
        /// <summary>
        /// 获取或设置创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 比较
        /// </summary>
        /// <param name="x">横向</param>
        /// <param name="y">纵向</param>
        public int Compare(DateTime x, DateTime y)
        {
            return y.CompareTo(x);
        }

    }
}
