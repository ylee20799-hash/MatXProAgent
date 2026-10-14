using AE.MatX.Model;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Common.DataCenter;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    CamerLightDevice
    ///功能描述:  提供相机光源设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供相机光源设备的设备控制与状态
    /// </summary>
    public class CamerLightDevice : ICamerLightDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化相机光源设备的新实例
        /// </summary>
        public CamerLightDevice()
        {
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.CameraLight).ToList();
            if (deviceEntities.Any())
            {
                CamerLightTopSerialDevice = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    CamerLightBottomSerialDevice = deviceEntities[1].Id;
                }
            }

            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
        }

        #region 属性

        /// <summary>
        /// 获取或设置相机光源标识
        /// </summary>
        public int CameraLightId { get; }
        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }

        /// <summary>
        /// 获取或设置相机光源顶部串口设备
        /// </summary>
        internal int CamerLightTopSerialDevice { get; private set; }

        /// <summary>
        /// 获取或设置相机光源底部串口设备
        /// </summary>
        internal int CamerLightBottomSerialDevice { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="lightId">光源标识</param>
        public MethodResult<bool> Switch(bool isOpen, int lightId)
        {
            try
            {
                int deviceId = CamerLightTopSerialDevice;
                if (lightId == 1)
                {
                    deviceId = CamerLightTopSerialDevice;
                }
                else if (lightId == 2)
                {
                    deviceId = CamerLightBottomSerialDevice;
                }
                var param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)(isOpen ? 1 : 0), deviceId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail("无该摄像灯编号");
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
