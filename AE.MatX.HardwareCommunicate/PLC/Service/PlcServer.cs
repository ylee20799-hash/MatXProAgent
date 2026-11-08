using System;
using System.Linq;
using System.Text;
using AE.MatX.Model.Enums;
using TouchSocket.Sockets;
using AE.MatX.Model.Models;
using System.Threading.Tasks;
using AE.MatX.Model.Interface;
using AE.MatX.Model.Entities.PLC;
using System.Collections.Generic;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;
using HslCommunication.Profinet.Siemens;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardwareCommunicate.PLC.Service
{
    /*****************************************************************************
    ///类名称:    PlcServer
    ///功能描述:  封装可编程控制器服务器的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装可编程控制器服务器的数据及相关操作
    /// </summary>
    public class PlcServer
    {
        /// <summary>
        /// 保存实例
        /// </summary>
        public static Dictionary<InstanceNumber,PlcServer> Instance = new Dictionary<InstanceNumber, PlcServer>();
        /// <summary>
        /// 获取实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        private static readonly object instanceLock = new();

        public static PlcServer GetInstance(InstanceNumber instanceNumber)
        {
            lock (instanceLock)
            {
                if (!Instance.TryGetValue(instanceNumber, out var instance))
                {
                    instance = new PlcServer();
                    Instance.Add(instanceNumber, instance);
                }
                return instance;
            }
        }
        /// <summary>
        /// 获取或设置西门子参数列表片选7
        /// </summary>
        public SiemensPlCS7Communicate SiemensPlCS7 { get; }
        /// <summary>
        /// 获取或设置西门子传输控制协议
        /// </summary>
        public ISiemensPlcCommunicate SiemensTcp { get;}
        /// <summary>
        /// 获取或设置西门子工业通信协议传输控制协议
        /// </summary>
        public ISiemensModbusCommunicate SiemensModbusTcp { get; }
        /// <summary>
        /// 保存工业通信协议参数服务
        /// </summary>
        private readonly IModbusParamService ModbusParamService;
        /// <summary>
        /// 初始化可编程控制器服务器的新实例
        /// </summary>
        private PlcServer()
        {
            SiemensTcp = new SiemensPlcCommunicate();
            SiemensPlCS7 = new SiemensPlCS7Communicate();
            SiemensModbusTcp = new SiemensModbusCommunicate();
            ModbusParamService = new ModbusParamService();
        }
        /// <summary>
        /// 获取工业通信协议参数按设备
        /// </summary>
        /// <param name="deviceId">设备标识</param>
        public List<ModbusParamEntity> GetModbusParamsByDevice(int deviceId)
        {
            return ModbusParamService.GetList(p=>p.DeviceId == deviceId && p.DeviceType == DeviceParamType.Device);
        }
        /// <summary>
        /// 获取工业通信协议参数按总线
        /// </summary>
        /// <param name="deviceId">设备标识</param>
        public List<ModbusParamEntity> GetModbusParamsByCan(int deviceId)
        {
            return ModbusParamService.GetList(p=>p.DeviceId == deviceId && p.DeviceType == DeviceParamType.Can);
        }

        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="modbusParam">工业通信协议参数</param>
        /// <param name="value">值</param>
        public MethodResult<bool> SetParams<T>(ModbusParamEntity modbusParam,T value)where T : struct
        {
            return SiemensModbusTcp.WriteRegister(modbusParam.RegisterAddress, value).GetAwaiter().GetResult();
        }
        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="modbusParam">工业通信协议参数</param>
        public MethodResult<T> GetParams<T>(ModbusParamEntity modbusParam)where T : struct
        {
            return SiemensModbusTcp.ReadRegister<T>(modbusParam.RegisterAddress);
        }
        /// <summary>
        /// 设置参数
        /// </summary>
        /// <param name="modbusParams">工业通信协议参数</param>
        /// <param name="key">加密密钥</param>
        /// <param name="value">值</param>
        /// <param name="deviceId">设备标识</param>
        public MethodResult<bool> SetParams<T>(List<ModbusParamEntity> modbusParams, string key,T value,int deviceId)where T : struct
        {
            ModbusParamEntity paramPosition = modbusParams.FirstOrDefault(p => p.Key == key);
            if (paramPosition is null)
            {
                return MethodResult<bool>.Fail($"{deviceId}_{key}设备参数未找到");
            }
            MethodResult<bool> result = SetParams(paramPosition, value);
            if (!result.IsSuccessful)
            {
                return MethodResult<bool>.Fail(result.Msg);
            }
            return MethodResult<bool>.Success();
        }
        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="modbusParams">工业通信协议参数</param>
        /// <param name="key">加密密钥</param>
        /// <param name="deviceId">设备标识</param>
        public MethodResult<T> GetParams<T>(List<ModbusParamEntity> modbusParams, string key, int deviceId) where T : struct
        {
            ModbusParamEntity paramPosition = modbusParams.FirstOrDefault(p => p.Key == key);
            if (paramPosition is null)
            {
                return MethodResult<T>.Fail($"{deviceId}_{key}设备参数未找到");
            }
            MethodResult<T> result = GetParams<T>(paramPosition);
            if (!result.IsSuccessful)
            {
                return MethodResult<T>.Fail(result.Msg);
            }
            return MethodResult<T>.Success(result.Data);
        }
    }
}
