using Dm;
using AE.MatX.Utility;
using System.Diagnostics;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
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
    public class SpinCoaterDevice : ISpinCoaterDevice
    {
        /// <summary>
        /// 初始化旋涂涂膜机设备的新实例
        /// </summary>
        public SpinCoaterDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.SpinCoater);
            if (result.IsSuccessful && result.Data.Any())
            {
                SpinCoater1 = result.Data[1];
                SpinCoater1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"旋涂|{key}", LoggerTypeEnum.Error);
                };
                SpinCoater1.ReceiveCallback = (key, bytes) =>
                {
                    sp1 = bytes;
                };
                SpinCoater1?.Connect();
                if (result.Data.Count > 1)
                {
                    SpinCoater2 = result.Data[0];
                    SpinCoater2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"旋涂|{key}", LoggerTypeEnum.Error);
                    };
                    SpinCoater2.ReceiveCallback = (key, bytes) =>
                    {
                        sp2 = bytes;
                    };
                    SpinCoater2?.Connect();
                }
                if (result.Data.Count > 2)
                {
                    SpinCoater3 = result.Data[2];
                    SpinCoater3.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"旋涂|{key}", LoggerTypeEnum.Error);
                    };
                    SpinCoater3.ReceiveCallback = (key, bytes) =>
                    {
                        sp3 = bytes;
                    };
                    SpinCoater3?.Connect();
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
        internal IDeviceBase SpinCoater1 { get; private set; }
        /// <summary>
        /// 获取或设置旋涂涂膜机2
        /// </summary>
        internal IDeviceBase SpinCoater2 { get; private set; }
        /// <summary>
        /// 获取或设置旋涂涂膜机3
        /// </summary>
        internal IDeviceBase SpinCoater3 { get; private set; }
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
                byte[] initBytes = SerialMessageHelper.SpinCoatInit();
                byte[] startByte = SerialMessageHelper.SpinCoatStart();
                if (spinCoaterId == 1)
                {
                    SpinCoater1.Send(initBytes);
                    Thread.Sleep(100);
                    SpinCoater1.Send(startByte);
                    return MethodResult<bool>.Success(true);
                }
                else if (spinCoaterId == 2)
                {
                    SpinCoater2.Send(initBytes);
                    Thread.Sleep(100);
                    SpinCoater2.Send(startByte);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该气吹编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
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
                byte[] startBytes = SerialMessageHelper.SpinCoatStart();
                byte[] recipeBytes = SerialMessageHelper.SpinCoatRecipe();
                byte[] normalBytes = SerialMessageHelper.SpinCoaterNormal();
                byte[] queryBytes = SerialMessageHelper.QuerySpinCoatStates();
                if (spinCoaterId == 1)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        SpinCoater1.Send(ParamsToCmd(speed, times, acc)[i]);
                        Thread.Sleep(100);
                    }
                    SpinCoater1.Send(normalBytes);
                    Thread.Sleep(100);
                    SpinCoater1.Send(recipeBytes);
                    Thread.Sleep(100);
                    SpinCoater1.Send(startBytes);
                    while (true)
                    {
                        SpinCoater1.Send(queryBytes);
                        if (sp1 != null)
                        {
                            if (sp1.ToHexStr() == BitConverter.ToString(SerialMessageHelper.IsStop()).Replace("-", " "))
                                break;
                        }
                        Thread.Sleep(500);
                    }
                    return MethodResult<bool>.Success(true);
                }
                else if (spinCoaterId == 2)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        SpinCoater2.Send(ParamsToCmd(speed, times, acc)[i]);
                        Thread.Sleep(100);
                    }
                    SpinCoater2.Send(normalBytes);
                    Thread.Sleep(100);
                    SpinCoater2.Send(recipeBytes);
                    Thread.Sleep(100);
                    SpinCoater2.Send(startBytes);
                    while (true)
                    {
                        SpinCoater2.Send(queryBytes);
                        if (sp2 != null)
                        {
                            if (sp2.ToHexStr() == BitConverter.ToString(SerialMessageHelper.IsStop()).Replace("-", " "))
                                break;
                        }
                        Thread.Sleep(500);
                    }
                    return MethodResult<bool>.Success(true);
                }
                else if (spinCoaterId == 3)
                {
                    queryBytes = SerialMessageHelper.NewQuerySpinCoatStates();
                    for (int i = 0; i < 4; i++)
                    {
                        if (speed[i] != 0 && times[i] != 0 && acc[i] != 0)
                        {
                            List<byte[]> parameter = GetParameters((int)speed[i], (int)times[i], (int)acc[i], i + 1);
                            foreach (var param in parameter)
                            {
                                SpinCoater3.Send(param);
                                Thread.Sleep(100);
                            }
                        }
                    }
                    while (true)
                    {
                        SpinCoater3.Send(queryBytes);
                        Thread.Sleep(500);
                        if (sp3.ToHexStr() == BitConverter.ToString(SerialMessageHelper.NewIsStop()).Replace("-", " "))
                            break;

                    }
                    return MethodResult<bool>.Success(true);
                }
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
        /// 获取参数
        /// </summary>
        /// <param name="speed">速度</param>
        /// <param name="times">次数</param>
        /// <param name="acc">验收</param>
        /// <param name="index">索引</param>
        public List<byte[]> GetParameters(int speed, int times, int acc, int index)
        {
            List<byte[]> paramList = new List<byte[]>();
            byte[] speedbytes = BitConverter.GetBytes((float)speed);
            byte[] speedBytes = new byte[] { speedbytes[0], speedbytes[1], speedbytes[3], speedbytes[2] };
            byte[] timebytes = BitConverter.GetBytes(times);
            byte[] timeBytes = new byte[] { timebytes[1], timebytes[0], timebytes[2], timebytes[3] };
            byte[] accBytes = BitConverter.GetBytes(acc);
            byte acchigh = accBytes[1];
            byte acclow = accBytes[0];
            paramList = SerialMessageHelper.NreSpinCoatRecipe(index);
            byte[] speedData = ByteHelper.ByteMerge(paramList[0], speedBytes);
            byte[] crc1 = CrcHelper.CRC16(speedData);   //计算校验码
            byte[] timeData = ByteHelper.ByteMerge(paramList[1], timeBytes);
            byte[] crc2 = CrcHelper.CRC16(timeData);   //计算校验码
            byte[] accData = ByteHelper.ByteMerge(paramList[2], new byte[] { acchigh, acclow });
            byte[] crc3 = CrcHelper.CRC16(accData);   //计算校验码
            return new List<byte[]>
            {
                ByteHelper.ByteMerge(speedData, crc1),
                ByteHelper.ByteMerge(timeData, crc2),
                ByteHelper.ByteMerge(accData, crc3)
            };
        }

        #endregion

    }
}
