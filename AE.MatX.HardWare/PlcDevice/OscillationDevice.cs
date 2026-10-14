using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.Model.Models.Command;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    OscillationDevice
    ///功能描述:  提供振荡设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供振荡设备的设备控制与状态
    /// </summary>
    public class OscillationDevice : IOscillationDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化振荡设备的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public OscillationDevice(int motorId)
        {
            MotorId = motorId;
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
        }

        #region 属性

        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }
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
        /// 打开
        /// </summary>
        /// <param name="hz">频率</param>
        public MethodResult<bool> Open(float hz)
        {
            try
            {
                var param = PlcServer.GetModbusParamsByCan(MotorId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.HZ.ToString(), hz, MotorId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)1, MotorId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail();
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        public MethodResult<bool> Stop()
        {
            try
            {
                var param = PlcServer.GetModbusParamsByCan(MotorId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)0, MotorId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail();
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 启动加热
        /// </summary>
        /// <param name="temperature">温度</param>
        public MethodResult<bool> StartHeat(float temperature)
        {
            try
            {
                var param = PlcServer.GetModbusParamsByCan(MotorId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Temperature.ToString(), temperature, MotorId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    @params = PlcServer.SetParams(param, ModbusParam.SwitchHeat.ToString(), (short)1, MotorId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail();
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }

        }

        /// <summary>
        /// 停止加热
        /// </summary>
        public MethodResult<bool> StopHeat()
        {
            try
            {
                var param = PlcServer.GetModbusParamsByCan(MotorId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.SwitchHeat.ToString(), (short)0, MotorId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail();
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 夹紧
        /// </summary>
        public MethodResult<bool> Clamping()
        {
            try
            {
               
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 释放
        /// </summary>
        public MethodResult<bool> Release()
        {
            try
            {
               
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 获取状态
        /// </summary>
        public MethodResult<OscillationStatusInfo> GetStatus()
        {
            try
            {
                OscillationStatusInfo info = new();
                //var bytes = CanMessageHelper.GetMotorStatus(out int frameId);
                //CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                //var receive = CanService.Instance.GetReceive((MotorId + 0x180).ToString("X2"));
                //if (receive == null)
                //{
                //    return MethodResult<OscillationStatusInfo>.Fail($"接收超时");
                //}
                //info.CurrentTemperature = ByteHelper.ByteArrayToFloat(receive.SubArray(0, 4));
                //info.ClampStatus = (ClampStatus)receive.SubArray(4, 1)[0];
                //info.RunStatus = (RunStatus)receive.SubArray(5, 1)[0];
                //info.HeatingStatus = (HeatingStatus)receive.SubArray(6, 1)[0];
                //receive = CanService.Instance.GetReceive((MotorId + 0x280).ToString("X2"));
                //if (receive == null)
                //{
                //    return MethodResult<OscillationStatusInfo>.Fail($"接收超时");
                //}
                //info.Speed = ByteHelper.ByteArrayToFloat(receive.SubArray(0, 4));
                return MethodResult<OscillationStatusInfo>.Success(info);
            }
            catch (Exception e)
            {
                return MethodResult<OscillationStatusInfo>.Fail($"{e}");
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
