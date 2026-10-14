using System.IO.Ports;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.Communicate.Models;
using AE.MatX.Communicate.Serial;
using AE.MatX.Communicate.CAN.ZLG;
using AE.MatX.Communicate.Network;

namespace AE.MatX.Communicate
{
    /*****************************************************************************
    ///类名称:    CommunicateService
    ///功能描述:  提供通信服务的业务服务
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供通信服务的业务服务
    /// </summary>
    public class CommunicateService : ICommunicateService
    {
        /// <summary>
        /// 初始化通信服务的新实例
        /// </summary>
        private CommunicateService()
        {

        }

        #region 属性

        /// <summary>
        /// 获取或设置总线列表
        /// </summary>
        private List<CanInfo> CanList { get; } = new();

        /// <summary>
        /// 获取或设置串口列表
        /// </summary>
        private List<SerialInfo> SerialList { get; } = new();

        /// <summary>
        /// 获取或设置实例
        /// </summary>
        public static CommunicateService Instance => lazy.Value;

        /// <summary>
        /// 获取或设置传输控制协议客户端列表
        /// </summary>
        private List<NetworkInfo> TcpClientList { get; } = new();

        /// <summary>
        /// 获取或设置传输控制协议服务器列表
        /// </summary>
        private List<NetworkInfo> TcpServerList { get; } = new();

        /// <summary>
        /// 保存延迟初始化
        /// </summary>
        private static readonly Lazy<CommunicateService> lazy = new(() => new CommunicateService());

        #endregion

        #region 辅助函数

        /// <summary>
        /// 初始化设备及其通信连接
        /// </summary>
        public MethodResult<bool> DeviceInitialize()
        {
            List<CommunicateDeviceInfo> communicates = AppSession.Instance.DeviceContext.CommunicateDeviceList;
            List<SerialDeviceInfo> serials = AppSession.Instance.DeviceContext.SerialDeviceList;
            List<CanDeviceInfo> cans = AppSession.Instance.DeviceContext.CanDeviceList;
            foreach (var device in serials)
            {
                SerialInfo serialInfoCh = new SerialInfo();
                serialInfoCh.Serial = new SerialService(device.PortName, device.BaudRate, (Parity)device.Parity, (StopBits)device.StopBits, dataBits: device.DataBits);
                serialInfoCh.DeviceInfo = device;
                SerialList.Add(serialInfoCh);
            }
            var serverInfos = communicates.Where(info => info.CommunicateType == CommunicateType.Server);
            foreach (var server in serverInfos)
            {
                NetworkInfo networkInfo = new NetworkInfo();
                networkInfo.Tcp = new TcpServer(server.IP, server.Port);
                networkInfo.DeviceInfo = server;
                TcpServerList.Add(networkInfo);
            }
            var clientInfos = communicates.Where(info => info.CommunicateType == CommunicateType.Client);
            foreach (var client in clientInfos)
            {
                //todo
                //NetworkInfo networkInfo = new NetworkInfo();
                //networkInfo.Tcp = new TcpClient(client.IP, client.Port);
                //networkInfo.DeviceInfo = client;
                //TcpClientList.Add(networkInfo);
            }
            var siemensS7Infos = communicates.Where(info => info.CommunicateType == CommunicateType.SiemensS7);

            foreach (var device in cans)
            {
                CanInfo canInfo = new CanInfo();
                canInfo.CAN = new ZlgCanService(device.DefineType, device.DeviceIndex, device.CanIndex, device.CanBaudRate);
                canInfo.DeviceInfo = device;
                CanList.Add(canInfo);
            }
            return MethodResult<bool>.Success(true);

        }

        /// <summary>
        /// 按设备类型获取设备集合
        /// </summary>
        /// <param name="deviceType">设备类型</param>
        public MethodResult<List<IDeviceBase>> GetDevicesByType(DeviceType deviceType)
        {
            var deviceList = new SortedList<int, IDeviceBase>();
            foreach (var serialInfo in SerialList.Where(info => info.DeviceInfo.Type == deviceType).ToList())
            {
                deviceList.Add(serialInfo.DeviceInfo.Index, serialInfo.Serial);
            }
            foreach (var serialInfo in TcpServerList.Where(info => info.DeviceInfo.Type == deviceType).ToList())
            {
                deviceList.Add(serialInfo.DeviceInfo.Index, serialInfo.Tcp);
            }
            foreach (var serialInfo in TcpClientList.Where(info => info.DeviceInfo.Type == deviceType).ToList())
            {
                deviceList.Add(serialInfo.DeviceInfo.Index, serialInfo.Tcp);
            }
            foreach (var serialInfo in CanList.Where(info => info.DeviceInfo.Type == deviceType).ToList())
            {
                deviceList.Add(serialInfo.DeviceInfo.Index, serialInfo.CAN);
            }
            return MethodResult<List<IDeviceBase>>.Success(deviceList.Values.ToList());
        }

        #endregion

    }
}
