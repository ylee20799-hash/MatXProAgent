using AE.MatX.Model;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using AE.MatX.Model.Entities.PLC;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardWare.PlcDevice
{
    /*****************************************************************************
    ///类名称:    AmbientLightDevice
    ///功能描述:  提供环境光源设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供环境光源设备的设备控制与状态
    /// </summary>
    public class AmbientLightDevice : IAmbientLightDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化环境光源设备的新实例
        /// </summary>
        /// <param name="motorId">电机标识</param>
        public AmbientLightDevice(int motorId)
        {
            MotorId = motorId;
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SetPlcInstance(InstanceNumber.Instance1);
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

        #region 主要方法

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public MethodResult<bool> Switch(bool isOpen)
        {
            try
            {
                var param = PlcServer.GetModbusParamsByCan(MotorId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)(isOpen ? 1 : 0), MotorId);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(@params.Data);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }

                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        #endregion

        #region 辅助方法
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
        /// 切换制动
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        public virtual MethodResult<bool> SwitchBrake(bool isOpen)
        {
            try
            {
                //var bytes = CanMessageHelper.SwitchBrake(MotorId, out int frameId, isOpen);
                //CanService.Instance.CanDevice.Send(bytes, frameId.ToString());
                return MethodResult<bool>.Success(true);
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }



        #endregion


    }
}
