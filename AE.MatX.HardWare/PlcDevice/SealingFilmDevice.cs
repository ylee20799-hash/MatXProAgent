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
    ///类名称:    SealingFilmDevice
    ///功能描述:  提供封膜膜设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供封膜膜设备的设备控制与状态
    /// </summary>
    public class SealingFilmDevice : ISealingFilmDevice, IMultipleInstance, IPlcDevice
    {

        /// <summary>
        /// 初始化封膜膜设备的新实例
        /// </summary>
        public SealingFilmDevice()
        {
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.AirBlow).ToList();
            if (deviceEntities.Any())
            {
                SealingFilm = deviceEntities[0].Id;
            }
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
        }
        #region 属性

        /// <summary>
        /// 获取或设置封膜膜
        /// </summary>
        internal int SealingFilm { get; private set; }

        /// <summary>
        /// 获取或设置可编程控制器服务器
        /// </summary>
        public PlcServer PlcServer { get; set; }
        /// <summary>
        /// 获取或设置是否多个实例
        /// </summary>
        public bool IsMultipleInstance { get; private set; }
        #endregion
        /// <summary>
        /// 封膜膜启动
        /// </summary>
        public MethodResult<bool> SealingFilmStart()
        {
            try
            {
                var param = PlcServer.GetModbusParamsByDevice(SealingFilm);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)1, SealingFilm);
                    if (@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Success(true);
                    }
                    else
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                }
                return MethodResult<bool>.Fail($"{SealingFilm}参数获取失败");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
            }
        }

        /// <summary>
        /// 封膜膜设置
        /// </summary>
        /// <param name="time">时间</param>
        /// <param name="Temperature">温度</param>
        public MethodResult<bool> SealingFilmSetting(int time, int Temperature)
        {
            try
            {
                var param = PlcServer.GetModbusParamsByDevice(SealingFilm);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Time.ToString(), (short)time, SealingFilm);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    @params = PlcServer.SetParams(param, ModbusParam.Temperature.ToString(), (short)Temperature, SealingFilm);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail($"{SealingFilm}参数获取失败");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail(e.ToString());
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
    }
}
