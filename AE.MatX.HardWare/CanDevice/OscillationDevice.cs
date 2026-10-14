using AE.MatX.Utility;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Model.Models.Command;

namespace AE.MatX.HardWare.CanDevice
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
    public class OscillationDevice : IOscillationDevice
    {
        /// <summary>
        /// 初始化振荡设备的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public OscillationDevice(int motorId)
        {
            CanService.Init();
            MotorId = motorId;
        }

        #region 属性

        /// <summary>
        /// 获取或设置电机标识
        /// </summary>
        public int MotorId { get; }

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
                var bytes = CanMessageHelper.OscillatorOpen(MotorId, out int frameId, hz);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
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
                var bytes = CanMessageHelper.OscillatorStop(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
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
                var bytes = CanMessageHelper.OscillatorOpenHeat(MotorId, out int frameId, temperature);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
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
                var bytes = CanMessageHelper.OscillatorStopHeat(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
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
                var bytes = CanMessageHelper.OscillatorClamping(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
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
                var bytes = CanMessageHelper.OscillatorRelease(MotorId, out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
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
                var bytes = CanMessageHelper.GetMotorStatus(out int frameId);
                CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                var receive = CanService.Instance.GetReceive((MotorId + 0x180).ToString("X2"));
                if (receive == null)
                {
                    return MethodResult<OscillationStatusInfo>.Fail($"接收超时");
                }
                info.CurrentTemperature = ByteHelper.ByteArrayToFloat(receive.SubArray(0, 4));
                info.ClampStatus = (ClampStatus)receive.SubArray(4, 1)[0];
                info.RunStatus = (RunStatus)receive.SubArray(5, 1)[0];
                info.HeatingStatus = (HeatingStatus)receive.SubArray(6, 1)[0];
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

        #endregion

    }
}
