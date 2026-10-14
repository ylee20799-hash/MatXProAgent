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
    ///类名称:    VacuumFlashDevice
    ///功能描述:  提供真空闪蒸设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供真空闪蒸设备的设备控制与状态
    /// </summary>
    public class VacuumFlashDevice : IVacuumFlashDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化真空闪蒸设备的新实例
        /// </summary>
        public VacuumFlashDevice()
        {
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.VCD).ToList();
            if (deviceEntities.Any())
            {
                VacuumFlash1 = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    VacuumFlash2 = deviceEntities[1].Id;
                }
            }
        }

        #region 属性
        /// <summary>
        /// 获取或设置真空干燥2
        /// </summary>
        byte[] VCD2 { get; set; }
        /// <summary>
        /// 获取或设置真空干燥1
        /// </summary>
        byte[] VCD1 { get; set; }
        /// <summary>
        /// 获取或设置真空闪蒸1
        /// </summary>
        internal int VacuumFlash1 { get; private set; }

        /// <summary>
        /// 获取或设置真空闪蒸2
        /// </summary>
        internal int VacuumFlash2 { get; private set; }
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
        /// 真空闪蒸解压
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashDecompression(int vcdId)
        {
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸门状态查询
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="isSuccess">是否成功</param>
        public MethodResult<bool> VacuumFlashDoorStateQuery(int vcdId, bool isSuccess)
        {
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸门切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashDoorSwitch(bool isOpen, int vcdId)
        {
            
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸初始化
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashInit(int vcdId)
        {
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸泵
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashPump(int vcdId)
        {
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸临时检测
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashTempDetection(int vcdId)
        {
            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸真空检测
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="Pressure">压力</param>
        public MethodResult<bool> VacuumFlashVacuumDetection(int vcdId, int Pressure)
        {

            return MethodResult<bool>.Success(true);
        }

        /// <summary>
        /// 真空闪蒸执行
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="time">时间</param>
        /// <param name="Pressure">压力</param>
        public async Task<MethodResult<bool>> VacuumFlashExecute(int vcdId, int time, int Pressure)
        {
            try
            {
                if (vcdId == 1)
                {

                    MethodResult<bool> result = PlcServer.SiemensPlCS7.Send("DB31.DBX1057.5", true);
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(result.Msg);
                    }
                    while (true)
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1050.4", true);
                        Thread.Sleep(500);
                        result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1050.4");
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3");
                            if (!result.IsSuccessful)
                            {
                                return MethodResult<bool>.Fail(result.Msg);
                            }
                            if (result.Data == false)
                                break;
                        }
                        //Thread.Sleep(500);
                        //if (PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3").Data == false)
                        //{
                        //    break;
                        //}
                    }
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1162.0", Pressure);
                    result = PlcServer.SiemensPlCS7.Send("DB31.DBX1057.6", true);
                    while (true)
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1050.4", true);
                        Thread.Sleep(500);
                        result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1050.4");
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            if (PlcServer.SiemensPlCS7.Read("DB30.DBW1484.0").Data <= (float)Pressure)
                            {
                                break;
                            }
                            //result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3");
                            //if (!result.IsSuccessful)
                            //{
                            //    return MethodResult<bool>.Fail(result.Msg);
                            //}
                            //if (result.Data == false)
                            //    break;
                        }
                        //Thread.Sleep(500);
                        //if (PlcServer.SiemensPlCS7.Read("DB30.DBW1114.0").Data <= (float)Pressure)
                        //{
                        //    break;
                        //}
                    }
                    await Task.Delay(time * 1000);
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1057.7", true);
                    while (true)
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1050.4", true);
                        Thread.Sleep(500);
                        result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1050.4");
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            if (PlcServer.SiemensPlCS7.Read("DB30.DBW1484.0").Data >= 94000)
                            {
                                break;
                            }
                            //result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3");
                            //if (!result.IsSuccessful)
                            //{
                            //    return MethodResult<bool>.Fail(result.Msg);
                            //}
                            //if (result.Data == false)
                            //    break;
                        }
                        //Thread.Sleep(500);
                        //if (PlcServer.SiemensPlCS7.Read("DB30.DBW1114.0").Data >= 94000)
                        //{
                        //    break;
                        //}
                    }
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1057.4", true);
                    while (true)
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1050.4", true);
                        Thread.Sleep(500);
                        result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1050.4");
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3");//1488
                            if (!result.IsSuccessful)
                            {
                                return MethodResult<bool>.Fail(result.Msg);
                            }
                            if (result.Data == true)
                                break;
                        }
                        //Thread.Sleep(500);
                        //if (PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1052.3").Data == true)
                        //{
                        //    break;
                        //}
                    }
                    return MethodResult<bool>.Success(true);
                }
                else if (vcdId == 2)
                {
                    MethodResult<bool> result = PlcServer.SiemensPlCS7.Send("DB31.DBX1058.7", true);
                    if (!result.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(result.Msg);
                    }
                    while (true)
                    {
                        Thread.Sleep(500);
                        if (PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1053.0").Data == false)
                        {
                            break;
                        }
                    }
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1172.0", Pressure);
                    result = PlcServer.SiemensPlCS7.Send("DB31.DBX1059.0", true);
                    while (true)
                    {
                        Thread.Sleep(500);
                        if (PlcServer.SiemensPlCS7.Read("DB30.DBW1476.0").Data <= (float)Pressure)
                        {
                            break;
                        }
                    }
                    await Task.Delay(time * 1000);
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1059.1", true);
                    while (true)
                    {
                        Thread.Sleep(500);
                        if (PlcServer.SiemensPlCS7.Read("DB30.DBW1476.0").Data >= 94000) //1480
                        {
                            break;
                        }
                    }
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1058.6", true);
                    while (true)
                    {
                        Thread.Sleep(500);
                        if (PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1053.0").Data == true)
                        {
                            break;
                        }
                    }
                    return MethodResult<bool>.Success(true);
                }
                    //int deviceId = VacuumFlash1;
                    //if (vcdId == 1)
                    //{
                    //    deviceId = VacuumFlash1;
                    //}
                    //else if (vcdId == 2)
                    //{
                    //    deviceId = VacuumFlash2;
                    //}
                    //List<ModbusParamEntity> param = PlcServer.GetModbusParamsByDevice(deviceId);
                    //if (param.Any())
                    //{
                    //    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Time.ToString(), (short)time, deviceId);
                    //    if (!@params.IsSuccessful)
                    //    {
                    //        return MethodResult<bool>.Fail(@params.Msg);
                    //    }
                    //    @params = PlcServer.SetParams(param, ModbusParam.Pressure.ToString(), (short)Pressure, deviceId);
                    //    if (!@params.IsSuccessful)
                    //    {
                    //        return MethodResult<bool>.Fail(@params.Msg);
                    //    }
                    //    @params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)1, deviceId);
                    //    if (!@params.IsSuccessful)
                    //    {
                    //        return MethodResult<bool>.Fail(@params.Msg);
                    //    }
                    //    while (true)
                    //    {
                    //        MethodResult<short> result = PlcServer.GetParams<short>(param, ModbusParam.Switch.ToString(), deviceId);
                    //        if (!result.IsSuccessful)
                    //        {
                    //            return MethodResult<bool>.Fail(result.Msg);
                    //        }
                    //        if (result.Data == 0) break;
                    //        Thread.Sleep(500);
                    //    }
                    //    return MethodResult<bool>.Success(true);
                    //}
                    return MethodResult<bool>.Fail("未找到闪蒸参数");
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

#endregion



