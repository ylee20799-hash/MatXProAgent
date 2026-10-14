using AE.MatX.Model;
using System.Diagnostics;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Entities;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    AirBlowingDevice
    ///功能描述:  提供气体吹气设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供气体吹气设备的设备控制与状态
    /// </summary>
    public class AirBlowingDevice : IAirBlowingDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化气体吹气设备的新实例
        /// </summary>
        public AirBlowingDevice()
        {
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.AirBlow).ToList();
            if (deviceEntities.Any())
            {
                AirBlowingSerialDevice1 = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    AirBlowingSerialDevice2 = deviceEntities[1].Id;
                }
            }
        }
        #region 属性

        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }
        /// <summary>
        /// 获取或设置气体吹气标识
        /// </summary>
        public int AirBlowingId { get; }

        /// <summary>
        /// 获取或设置气体吹气串口设备1
        /// </summary>
        internal int AirBlowingSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置气体吹气串口设备2
        /// </summary>
        internal int AirBlowingSerialDevice2 { get; private set; }

        #endregion

        #region 辅助函数
        /// <summary>
        /// 切换实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public bool SwitchInstance(InstanceNumber instanceNumber)
        {
            SetPlcInstance(instanceNumber);
            IsMultipleInstance = true;
            ReleaseAction();
            return true;
        }

        /// <summary>
        /// 释放动作
        /// </summary>
        public void ReleaseAction()
        {
            try
            {
                DelegateCenter.SwitchInstanceFunc -= SwitchInstance;
            }
            catch (Exception e)
            {

            }
        }
        /// <summary>
        /// 设置可编程控制器实例
        /// </summary>
        /// <param name="instanceNumber">实例编号</param>
        public void SetPlcInstance(InstanceNumber instanceNumber)
        {
            PlcServer = PlcServer.GetInstance(instanceNumber);
        }
        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="airBlowingId">气体吹气标识</param>
        public MethodResult<bool> Switch(bool isOpen, int airBlowingId)
        {
            try
            {
                if (airBlowingId == 1)
                {
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1051.5", isOpen);
                }
                else if (airBlowingId == 2)
                {
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1051.6", isOpen);
                }
                    //int deviceId = AirBlowingSerialDevice1;
                    //if (airBlowingId == 1)
                    //{
                    //    deviceId = AirBlowingSerialDevice1;
                    //}
                    //else if (airBlowingId == 2)
                    //{
                    //    deviceId = AirBlowingSerialDevice2;
                    //}
                    //var param = PlcServer.GetModbusParamsByDevice(deviceId);
                    //if (param.Any())
                    //{
                    //    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)(isOpen ? 1 : 0), deviceId);
                    //    if (@params.IsSuccessful)
                    //    {
                    //        return MethodResult<bool>.Success(@params.Data);
                    //    }
                    //    else
                    //    {
                    //        return MethodResult<bool>.Fail(@params.Msg);
                    //    }
                    //}
                    return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 设置时间
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="airBlowingId">气体吹气标识</param>
        public MethodResult<bool> SetTime(short time, int airBlowingId)
        {
            try
            {
                int deviceId = AirBlowingSerialDevice1;
                if (airBlowingId == 1)
                {
                    deviceId = AirBlowingSerialDevice1;
                }
                else if (airBlowingId == 2)
                {
                    deviceId = AirBlowingSerialDevice2;
                }
                var param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Time.ToString(),(time), deviceId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 气体吹气
        /// </summary>
        /// <param name="airBlowingId">气体吹气标识</param>
        /// <param name="time">时间</param>
        public async Task<MethodResult<bool>> AirBlowing(int airBlowingId, int time = 3)
        {
            try
            {
                byte[] openBytes = SerialMessageHelper.AirBlowingSwitch(true);
                byte[] closeBytes = SerialMessageHelper.AirBlowingSwitch(false);
                if (airBlowingId == 1)
                {
                    Switch(true, airBlowingId);
                    await Task.Delay(time * 1000);
                    Switch(false, airBlowingId);
                    return MethodResult<bool>.Success(true);
                }
                else if (airBlowingId == 2)
                {
                    Switch(true, airBlowingId);
                    await Task.Delay(time * 1000);
                    Switch(false, airBlowingId);
                    return MethodResult<bool>.Success(true);
                }
                else if (airBlowingId == 3)
                {
                    Switch(true, 1);
                    Switch(true, 1);
                    await Task.Delay(time * 1000);
                    Switch(false, 2);
                    Switch(false, 2);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
