using AE.MatX.Model;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    VacuumPumpDevice
    ///功能描述:  提供真空泵设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供真空泵设备的设备控制与状态
    /// </summary>
    public class VacuumPumpDevice : IVacuumPumpDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化真空泵设备的新实例
        /// </summary>
        public VacuumPumpDevice()
        {
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.AtmoVacuumPump).ToList();
            if (deviceEntities.Any())
            {
                AtmoVacuumSerialDevice = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    SpinVacuumSerialDevice1 = deviceEntities[1].Id;
                }
                if (deviceEntities.Count > 2)
                {
                    SpinVacuumSerialDevice2 = deviceEntities[2].Id;
                }
            }
        }

        #region 属性

        /// <summary>
        /// 获取或设置旋涂真空泵标识
        /// </summary>
        public int SpinVacuumPumpId { get; set; }

        /// <summary>
        /// 获取或设置大气真空串口设备
        /// </summary>
        internal int AtmoVacuumSerialDevice { get; private set; }

        /// <summary>
        /// 获取或设置旋涂真空串口设备1
        /// </summary>
        internal int SpinVacuumSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置旋涂真空串口设备2
        /// </summary>
        internal int SpinVacuumSerialDevice2 { get; private set; }
        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 真空泵切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="vacuumPumpId">真空泵标识</param>
        public MethodResult<bool> VacuumPumpSwitch(bool isOpen, int vacuumPumpId)
        {
            try
            {
                switch (vacuumPumpId)
                {
                    case 1:
                        return SpinVacuumPumpSwitch(isOpen, 1);
                    case 2:
                        return SpinVacuumPumpSwitch(isOpen, 2);
                    case 3:
                        return AtmoVacuumPumpSwitch(isOpen);
                    case 4:
                        var isSuccess = SpinVacuumPumpSwitch(isOpen, 1);
                        if (isSuccess.IsSuccessful)
                        {
                            isSuccess = SpinVacuumPumpSwitch(isOpen, 2);
                        }
                        else { return MethodResult<bool>.Fail("真空泵1开关失败"); }
                        if (isSuccess.IsSuccessful)
                        {
                            isSuccess = AtmoVacuumPumpSwitch(isOpen);
                            return isSuccess;
                        }
                        else { return MethodResult<bool>.Fail("真空泵开关失败"); }
                }
                return MethodResult<bool>.Fail("无该真空泵编号");
            }
            catch (Exception e)
            {

                throw;
            }
        }

        /// <summary>
        /// 大气真空泵切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> AtmoVacuumPumpSwitch(bool isOpen)
        {
            try
            {
                if (AtmoVacuumSerialDevice != 0)
                {
                    var param = PlcServer.GetModbusParamsByDevice(AtmoVacuumSerialDevice);
                    if (param.Any())
                    {
                        MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)(isOpen ? 1 : 0), AtmoVacuumSerialDevice);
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
                return MethodResult<bool>.Fail("无该氛围真空泵编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 旋涂真空泵切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="spinId">旋涂标识</param>
        public MethodResult<bool> SpinVacuumPumpSwitch(bool isOpen, int spinId)
        {
            try
            {
                int deviceId = SpinVacuumSerialDevice1;
                if (spinId == 1)
                {
                    deviceId = SpinVacuumSerialDevice1;
                }
                else if (spinId == 2)
                {
                    deviceId = SpinVacuumSerialDevice2;
                }
                var param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)(isOpen ? 1 : 0), deviceId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(true);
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
        #endregion

    }
}
