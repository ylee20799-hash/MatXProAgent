using Dm;
using AE.MatX.Model;
using AE.MatX.Utility;
using System.Diagnostics;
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
    ///类名称:    SpinCoaterDevice
    ///功能描述:  提供旋涂涂膜机设备的设备控制与状态
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供旋涂涂膜机设备的设备控制与状态
    /// </summary>
    public class SpinCoaterDevice : ISpinCoaterDevice, IMultipleInstance, IPlcDevice
    {
        /// <summary>
        /// 初始化旋涂涂膜机设备的新实例
        /// </summary>
        public SpinCoaterDevice()
        {
            DelegateCenter.SwitchInstanceFunc += SwitchInstance;
            SwitchInstance(InstanceNumber.Instance1);
            var deviceEntities = AppSession.Instance.DeviceContext.PlcDeviceList.Where(d => d.Type == DeviceType.SpinCoater).ToList();
            if (deviceEntities.Any())
            {
                SpinCoater1 = deviceEntities[0].Id;
                if (deviceEntities.Count > 1)
                {
                    SpinCoater2 = deviceEntities[1].Id;
                }
                if (deviceEntities.Count > 2)
                {
                    SpinCoater3 = deviceEntities[2].Id;
                }
            }
        }

        #region 属性
        /// <summary>
        /// 获取或设置速度3
        /// </summary>
        byte[] sp3 { get; set; }
        /// <summary>
        /// 获取或设置速度2
        /// </summary>
        byte[] sp2 { get; set; }
        /// <summary>
        /// 获取或设置速度1
        /// </summary>
        byte[] sp1 { get; set; }
        /// <summary>
        /// 获取或设置旋涂涂膜机1
        /// </summary>
        internal int SpinCoater1 { get; private set; }
        /// <summary>
        /// 获取或设置旋涂涂膜机2
        /// </summary>
        internal int SpinCoater2 { get; private set; }
        /// <summary>
        /// 获取或设置旋涂涂膜机3
        /// </summary>
        internal int SpinCoater3 { get; private set; }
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
        /// 旋涂涂膜机初始化
        /// </summary>
        /// <param name="spinCoaterId">旋涂涂膜机标识</param>
        public MethodResult<bool> SpinCoaterInit(int spinCoaterId)
        {
            try
            {
                int deviceId = SpinCoater1;
                if (spinCoaterId == 1)
                {
                    deviceId = SpinCoater1;
                }
                else if (spinCoaterId == 2)
                {
                    deviceId = SpinCoater2;
                }
                List<ModbusParamEntity> param = PlcServer.GetModbusParamsByDevice(deviceId);
                if (param.Any())
                {
                    MethodResult<bool> @params = PlcServer.SetParams(param, ModbusParam.Init.ToString(), (short)1, deviceId);
                    if (!@params.IsSuccessful)
                    {
                        return MethodResult<bool>.Fail(@params.Msg);
                    }
                    //@params = PlcServer.SetParams(param, ModbusParam.Switch.ToString(), (short)1, deviceId);
                    //if (!@params.IsSuccessful)
                    //{
                    //    return MethodResult<bool>.Fail(@params.Msg);
                    //}
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该旋涂编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }
        /// <summary>
        /// 检查布尔值
        /// </summary>
        /// <param name="adress">地址</param>
        /// <param name="num">数量</param>
        private bool CheckBool(string adress, bool num)
        {
            var result = PlcServer.SiemensPlCS7.ReadBool(adress);
            if (result.Data == num)
            {
                return true;
            }
            else return false;
        }
        /// <summary>
        /// 旋涂涂膜机启动
        /// </summary>
        /// <param name="speed">速度</param>
        /// <param name="times">次数</param>
        /// <param name="acc">验收</param>
        /// <param name="spinCoaterId">旋涂涂膜机标识</param>
        public MethodResult<bool> SpinCoaterStart(int?[] speed, int?[] times, int?[] acc, int spinCoaterId)
        {
            try
            {
                if (spinCoaterId == 1)
                {
                    Thread.Sleep(300000);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1076", 1);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1082.0", 2);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1088.0", 3);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1094.0", 4);

                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1078.0", 5);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1084.0", 6);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1090.0", 7);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1096.0", 8);

                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1080.0", 9);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1086.0", 10);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1092.0", 11);
                    //PlcServer.SiemensPlCS7.Send("DB31.DBW1098.0", 12);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1076", (short)speed[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1082.0", (short)speed[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1088.0", (short)speed[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1094.0", (short)speed[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBW1078.0", (short)times[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1084.0", (short)times[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1090.0", (short)times[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1096.0", (short)times[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBW1080.0", (short)acc[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1086.0", (short)acc[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1092.0", (short)acc[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1098.0", (short)acc[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBX1056.1", true);
                    if (!CheckBool("DB31.DBX1056.1", true))
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1056.1", true);
                    }
                
                    Thread.Sleep((int)times.Sum() * 1000);
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1056.5", true);
                    if (!CheckBool("DB31.DBX1056.5", true))
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1056.5", true);
                    }
                    while (true)
                    {
                        MethodResult<bool> result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1051.1");
                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            PlcServer.SiemensPlCS7.Send("DB31.DBX1056.5", false);
                            if (!CheckBool("DB31.DBX1056.5", false))
                            {
                                PlcServer.SiemensPlCS7.Send("DB31.DBX1056.5", false);
                            }
                            return MethodResult<bool>.Success(true);

                        }


                    }
                }
                else if (spinCoaterId == 2)
                {

                    PlcServer.SiemensPlCS7.Send("DB31.DBW1100.0", (short)speed[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1106.0", (short)speed[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1112.0", (short)speed[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1118.0", (short)speed[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBW1102.0", (short)times[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1108.0", (short)times[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1114.0", (short)times[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1120.0", (short)times[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBW1104.0", (short)acc[0]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1110.0", (short)acc[1]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1116.0", (short)acc[2]);
                    PlcServer.SiemensPlCS7.Send("DB31.DBW1122.0", (short)acc[3]);

                    PlcServer.SiemensPlCS7.Send("DB31.DBX1056.6", true);
                    if (!CheckBool("DB31.DBX1056.6", true))
                    {
                        PlcServer.SiemensPlCS7.Send("DB31.DBX1056.6", true);
                    }
                    Thread.Sleep((int)times.Sum() * 1000);
                    PlcServer.SiemensPlCS7.Send("DB31.DBX1057.2", true);
                    while (true)
                    {
                        MethodResult<bool> result = PlcServer.SiemensPlCS7.ReadBool("DB30.DBX1051.6");

                        if (!result.IsSuccessful)
                        {
                            return MethodResult<bool>.Fail(result.Msg);
                        }
                        if (result.Data == false)
                        {
                            PlcServer.SiemensPlCS7.Send("DB31.DBX1057.2", false);
                            if (!CheckBool("DB31.DBX1057.2", false))
                            {
                                PlcServer.SiemensPlCS7.Send("DB31.DBX1057.2", false);
                            }
                            return MethodResult<bool>.Success(true);

                        }


                    }
                }

                return MethodResult<bool>.Success(true);
                //if (spinCoaterId == 1 || spinCoaterId == 2)
                //{
                //    int deviceId = SpinCoater1;
                //    if (spinCoaterId == 1)
                //    {
                //        deviceId = SpinCoater1;
                //    }
                //    else if (spinCoaterId == 2)
                //    {
                //        deviceId = SpinCoater2;
                //    }
                //    List<ModbusParamEntity> param = PlcServer.GetModbusParamsByDevice(deviceId);
                //    if (param.Any())
                //    {
                //        for (int i = 0; i < speed.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Speed{i + 1}", (short)(speed[i] ?? 0), deviceId);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        for (int i = 0; i < times.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Time{i + 1}", (short)(times[i] ?? 0), deviceId);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        for (int i = 0; i < acc.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Acc{i + 1}", (short)(acc[i] ?? 0), deviceId);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        while (true)
                //        {
                //            MethodResult<short> result = PlcServer.GetParams<short>(param, ModbusParam.Switch.ToString(), deviceId);
                //            if (!result.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(result.Msg);
                //            }
                //            if (result.Data == 0) break;
                //            Thread.Sleep(500);
                //        }
                //        return MethodResult<bool>.Success(true);
                //    }
                //    return MethodResult<bool>.Fail("无该旋涂编号");
                //}

                //else if (spinCoaterId == 3)
                //{
                //    List<ModbusParamEntity> param = PlcServer.GetModbusParamsByDevice(SpinCoater3);
                //    if (param.Any())
                //    {
                //        for (int i = 0; i < speed.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Speed{i + 1}", (short)(speed[i] ?? 0), SpinCoater3);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        for (int i = 0; i < times.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Time{i + 1}", (short)(times[i] ?? 0), SpinCoater3);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        for (int i = 0; i < acc.Length; i++)
                //        {
                //            MethodResult<bool> @params = PlcServer.SetParams(param, $"Acc{i + 1}", (short)(acc[i] ?? 0), SpinCoater3);
                //            if (!@params.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(@params.Msg);
                //            }
                //        }
                //        while (true)
                //        {
                //            MethodResult<short> result = PlcServer.GetParams<short>(param, ModbusParam.Switch.ToString(), SpinCoater3);
                //            if (!result.IsSuccessful)
                //            {
                //                return MethodResult<bool>.Fail(result.Msg);
                //            }
                //            if (result.Data == 0) break;
                //            Thread.Sleep(500);
                //        }
                //        return MethodResult<bool>.Success(true);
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
        /// 参数目标命令
        /// </summary>
        /// <param name="speed">速度</param>
        /// <param name="times">次数</param>
        /// <param name="acc">验收</param>
        public byte[][] ParamsToCmd(int?[] speed, int?[] times, int?[] acc)
        {
            byte[][] paramData = new byte[][]
            {
                [0x01, 0x06, 0x11, 0x00], //1speed
                [0x01, 0x06, 0x11, 0x01], //1time
                [0x01, 0x06, 0x11, 0x02], //1acc
                [0x01, 0x06, 0x11, 0x03], //2s
                [0x01, 0x06, 0x11, 0x04], //2t
                [0x01, 0x06, 0x11, 0x05], //2a
                [0x01, 0x06, 0x11, 0x06], //3s
                [0x01, 0x06, 0x11, 0x07], //3t
                [0x01, 0x06, 0x11, 0x08], //3a
                [0x01, 0x06, 0x11, 0x09], //4s
                [0x01, 0x06, 0x11, 0x0a], //4t
                [0x01, 0x06, 0x11, 0x0b]  //4a
            };
            for (int i = 0; i < 12; i++)
            {
                paramData[i][2] += (byte)0;
            }
            byte[][] paramValue = new byte[][]
            {
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
                [0,0],
            };
            byte[][] paramCmd = new byte[][]
            {
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8],
                new byte[8]
            };
            for (int i = 0; i < 4; i++)
            {
                paramValue[3 * i][0] = (byte)(speed[i] >> 8);
                paramValue[3 * i][1] = (byte)(speed[i]);

                paramValue[1 + 3 * i][0] = (byte)(times[i] >> 8);
                paramValue[1 + 3 * i][1] = (byte)(times[i]);

                paramValue[2 + 3 * i][0] = (byte)(acc[i] >> 8);
                paramValue[2 + 3 * i][1] = (byte)(acc[i]);
            }
            for (int i = 0; i < 12; i++)
            {
                byte[] data = ByteHelper.ByteMerge(paramData[i], paramValue[i]); //数据拼接
                byte[] crc = CrcHelper.CRC16(data);   //计算校验码
                paramCmd[i] = ByteHelper.ByteMerge(data, crc);    //拼接校验码与数据
            }
            return paramCmd;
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
