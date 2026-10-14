using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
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
    public class VacuumPumpDevice : IVacuumPumpDevice
    {
        /// <summary>
        /// 初始化真空泵设备的新实例
        /// </summary>
        public VacuumPumpDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.AtmoVacuumPump);
            if (result.IsSuccessful && result.Data.Any())
            {
                AtmoVacuumSerialDevice = result.Data[0];
                AtmoVacuumSerialDevice.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"大气真空泵|{key}", LoggerTypeEnum.Error);
                };
                //  AtmoVacuumSerialDevice?.Connect();
                if (result.Data.Count > 1)
                {
                    SpinVacuumSerialDevice1 = result.Data[1];
                    SpinVacuumSerialDevice1.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"旋转真空泵|{key}", LoggerTypeEnum.Error);
                    };
                    SpinVacuumSerialDevice1?.Connect();
                }
                if (result.Data.Count > 2)
                {
                    SpinVacuumSerialDevice2 = result.Data[2];
                    SpinVacuumSerialDevice2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"旋转真空泵|{key}", LoggerTypeEnum.Error);
                    };
                    SpinVacuumSerialDevice2?.Connect();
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
        internal IDeviceBase AtmoVacuumSerialDevice { get; private set; }

        /// <summary>
        /// 获取或设置旋涂真空串口设备1
        /// </summary>
        internal IDeviceBase SpinVacuumSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置旋涂真空串口设备2
        /// </summary>
        internal IDeviceBase SpinVacuumSerialDevice2 { get; private set; }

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
                byte[] solenoidValveBytes = SerialMessageHelper.SolenoidValveSwitch(isOpen);
                byte[] atmoVacuumPumpBytes = SerialMessageHelper.AtmoVacuumPumpSwitch(isOpen);
                if (AtmoVacuumSerialDevice is not null)
                {
                    if (isOpen)
                    {
                        AtmoVacuumSerialDevice.Send(solenoidValveBytes);
                        AtmoVacuumSerialDevice.Send(atmoVacuumPumpBytes);
                        return MethodResult<bool>.Success(true);
                    }
                    else
                    {
                        AtmoVacuumSerialDevice.Send(atmoVacuumPumpBytes);
                        AtmoVacuumSerialDevice.Send(solenoidValveBytes);
                        return MethodResult<bool>.Success(true);
                    }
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
                byte[] spinVacuumPumpBytes = SerialMessageHelper.SpinVacuumPumpSwitch(isOpen);

                if (isOpen)
                {
                    switch (spinId)
                    {
                        case 1:
                            SpinVacuumSerialDevice1.Send(spinVacuumPumpBytes);
                            break;
                        case 2:
                            SpinVacuumSerialDevice2.Send(spinVacuumPumpBytes);
                            break;
                    }
                    return MethodResult<bool>.Success(true);
                }
                else
                {
                    switch (spinId)
                    {
                        case 1:
                            SpinVacuumSerialDevice1.Send(spinVacuumPumpBytes);
                            break;
                        case 2:
                            SpinVacuumSerialDevice2.Send(spinVacuumPumpBytes);
                            break;
                    }
                    return MethodResult<bool>.Success(true);
                }
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

    }
}
