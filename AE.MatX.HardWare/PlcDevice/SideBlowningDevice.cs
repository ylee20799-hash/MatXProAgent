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
    ///类名称:    SideBlowningDevice
    ///功能描述:  提供侧向吹气设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供侧向吹气设备的设备控制与状态
    /// </summary>
    public class SideBlowningDevice : ISideBlowningDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化侧向吹气设备的新实例
        /// </summary>
        public SideBlowningDevice()
        {
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.SideBlown).ToList();
            if (deviceEntities.Any())
            {
                SideBlowningSerialDevice1 = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    SideBlowningSerialDevice2 = deviceEntities[1].Id;
                }
            }
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
        }

        #region 属性

        /// <summary>
        /// 获取或设置侧向吹气标识
        /// </summary>
        public int SideBlowningId { get; }

        /// <summary>
        /// 获取或设置侧向吹气串口设备1
        /// </summary>
        internal int SideBlowningSerialDevice1 { get; private set; }

        /// <summary>
        /// 获取或设置侧向吹气串口设备2
        /// </summary>
        internal int SideBlowningSerialDevice2 { get; private set; }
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
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="sideBlowningId">侧向吹气标识</param>
        public MethodResult<bool> Switch(bool isOpen, int sideBlowningId)
        {
            try
            {
                int deviceId = SideBlowningSerialDevice1;
                if (sideBlowningId == 1)
                {
                    deviceId = SideBlowningSerialDevice1;
                }
                else if (sideBlowningId == 2)
                {
                    deviceId = SideBlowningSerialDevice2;
                }
                else if (sideBlowningId == 3)
                {
                    var methodResult1 = Switch(isOpen, 1);
                    var methodResult2 = Switch(isOpen, 2);
                    if (methodResult1.IsSuccessful && methodResult2.IsSuccessful)
                    {
                        return MethodResult<bool>.Success();
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(methodResult1.Msg + methodResult2.Msg);
                    }

                }
                var param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), isOpen ? 1 : 0, deviceId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail("无该侧吹编号");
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
