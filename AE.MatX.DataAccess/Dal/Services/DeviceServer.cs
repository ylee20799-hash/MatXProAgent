using SqlSugar;
using AE.MatX.Model.Models;
using AE.MatX.Model.Entities;
using AE.MatX.DataAccess.Dal.IServices;

namespace AE.MatX.DataAccess.Dal.Services
{
    /*****************************************************************************
    ///类名称:    DeviceServer
    ///功能描述:  封装设备服务器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装设备服务器的数据及相关操作
    /// </summary>
    public class DeviceServer : ServicesBase<DeviceEntity>, IDeviceServer
    {
        /// <summary>
        /// 获取通信设备信息
        /// </summary>
        public List<CommunicateDeviceInfo> GetCommunicateDeviceInfos()
        {
            var query = db.Client.Queryable<DeviceEntity, CommunicateConfigEntity>((u, o) => new object[]
                {
                    JoinType.Inner, u.Id == o.DeviceId
                })
                .Select((u, o) => new CommunicateDeviceInfo()
                {
                    IP = o.IP,
                    Port = o.Port,
                    Type = u.Type,
                    Index = u.Index,
                    DeviceId = u.Id,
                    CommunicateType = o.CommunicateType,
                }).ToList();
            return query;
        }

        /// <summary>
        /// 获取串口设备信息
        /// </summary>
        public List<SerialDeviceInfo> GetSerialDeviceInfos()
        {
            var query = db.Client.Queryable<DeviceEntity, SerialPortConfigEntity>((u, o) => new object[]
                {
                    JoinType.Inner, u.Id == o.DeviceId
                })
                .Select((u, o) => new SerialDeviceInfo()
                {
                    Type = u.Type,
                    Index = u.Index,
                    DeviceId = u.Id,
                    Parity = o.Parity,
                    DataBits = o.DataBits,
                    BaudRate = o.BaudRate,
                    PortName = o.PortName,
                    StopBits = o.StopBits
                }).ToList();
            return query;
        }

        /// <summary>
        /// 获取总线设备信息
        /// </summary>
        public List<CanDeviceInfo> GetCanDeviceInfos()
        {
            var query = db.Client.Queryable<DeviceEntity, CanConfigEntity>((u, o) => new object[]
                {
                    JoinType.Inner, u.Id == o.DeviceId
                })
                .Select((u, o) => new CanDeviceInfo()
                {
                    Type = u.Type,
                    DeviceId = u.Id,
                    Index = u.Index,
                    CanIndex = o.CanIndex,
                    DefineType = o.DefineType,
                    CanBaudRate = o.CanBaudRate,
                    DeviceIndex = o.DeviceIndex
                }).ToList();
            return query;
        }
    }
}
