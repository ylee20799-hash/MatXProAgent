using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;

namespace AE.MatX.HardWare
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
    public class VacuumFlashDevice : IVacuumFlashDevice
    {
        /// <summary>
        /// 初始化真空闪蒸设备的新实例
        /// </summary>
        public VacuumFlashDevice()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.VCD);
            if (result.IsSuccessful && result.Data.Any())
            {
                VacuumFlash1 = result.Data[1];
                VacuumFlash1.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"闪蒸|{key}", LoggerTypeEnum.Error);
                };
                VacuumFlash1.ReceiveCallback = (key, bytes) =>
                {
                    VCD1 = bytes;
                };
                VacuumFlash1?.Connect();
                if (result.Data.Count > 1)
                {
                    VacuumFlash2 = result.Data[0];
                    VacuumFlash2.ConnectFailedCallback = (key, msg) =>
                    {
                        MyLogHelper.Device($"连接失败{msg}", $"闪蒸|{key}", LoggerTypeEnum.Error);
                    };
                    VacuumFlash2.ReceiveCallback = (key, bytes) =>
                    {
                        VCD2 = bytes;
                    };
                    VacuumFlash2?.Connect();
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
        internal IDeviceBase VacuumFlash1 { get; private set; }

        /// <summary>
        /// 获取或设置真空闪蒸2
        /// </summary>
        internal IDeviceBase VacuumFlash2 { get; private set; }

        #endregion

        #region 辅助函数

        /// <summary>
        /// 真空闪蒸解压
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashDecompression(int vcdId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.VCDDecompression();
                if (vcdId == 1)
                {
                    VacuumFlash1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (vcdId == 2)
                {
                    VacuumFlash2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该闪蒸编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 真空闪蒸门状态查询
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="isSuccess">是否成功</param>
        public MethodResult<bool> VacuumFlashDoorStateQuery(int vcdId, bool isSuccess)
        {
            byte[] bytes = SerialMessageHelper.VCDDoorStateQuery(isSuccess);
            if (vcdId == 1)
            {
                VacuumFlash1.Send(bytes);
                if (InputCheck(VCD1))
                    return MethodResult<bool>.Success(true);
                else
                    return MethodResult<bool>.Success(false);
            }
            else if (vcdId == 2)
            {
                VacuumFlash2.Send(bytes);
                if (InputCheck(VCD2))
                    return MethodResult<bool>.Success(true);
                else
                    return MethodResult<bool>.Success(false);
            }

            throw new NotImplementedException();
        }

        /// <summary>
        /// 真空闪蒸门切换
        /// </summary>
        /// <param name="isOpen">是否打开</param>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashDoorSwitch(bool isOpen, int vcdId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.VCDDoorSwitch(isOpen);
                if (vcdId == 1)
                {
                    VacuumFlash1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (vcdId == 2)
                {
                    VacuumFlash2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该闪蒸编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 真空闪蒸初始化
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashInit(int vcdId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.VCDInitialize();
                if (vcdId == 1)
                {
                    VacuumFlash1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (vcdId == 2)
                {
                    VacuumFlash2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该闪蒸编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 真空闪蒸泵
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashPump(int vcdId)
        {
            try
            {
                byte[] bytes = SerialMessageHelper.VCDPump();
                if (vcdId == 1)
                {
                    VacuumFlash1.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                else if (vcdId == 2)
                {
                    VacuumFlash2.Send(bytes);
                    return MethodResult<bool>.Success(true);
                }
                return MethodResult<bool>.Fail("无该闪蒸编号");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 真空闪蒸临时检测
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        public MethodResult<bool> VacuumFlashTempDetection(int vcdId)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 真空闪蒸真空检测
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="Pressure">压力</param>
        public MethodResult<bool> VacuumFlashVacuumDetection(int vcdId, int Pressure)
        {

            try
            {
                byte[] bytes = SerialMessageHelper.VCDVacuumDetection();
                if (Pressure <= 10)
                {
                    if (vcdId == 1)
                    {
                        VacuumFlash1.Send(bytes);
                        if (PressureCheck(VCD1) == 1)
                            return MethodResult<bool>.Success(true);
                        else
                            return MethodResult<bool>.Success(false);
                    }
                    else if (vcdId == 2)
                    {
                        VacuumFlash2.Send(bytes);
                        if (PressureCheck(VCD2) == 1)
                            return MethodResult<bool>.Success(true);
                        else
                            return MethodResult<bool>.Success(false);
                    }
                    return MethodResult<bool>.Fail("无该闪蒸编号");
                }
                if (Pressure >= 93000)
                {
                    if (vcdId == 1)
                    {
                        VacuumFlash1.Send(bytes);
                        if (PressureCheck(VCD1) == 0)
                            return MethodResult<bool>.Success(true);
                        else
                            return MethodResult<bool>.Success(false);
                    }
                    else if (vcdId == 2)
                    {
                        VacuumFlash2.Send(bytes);
                        if (PressureCheck(VCD2) == 0)
                            return MethodResult<bool>.Success(true);
                        else
                            return MethodResult<bool>.Success(false);
                    }
                    return MethodResult<bool>.Fail("无该闪蒸编号");
                }
                return MethodResult<bool>.Fail("无该压力值");
            }
            catch (Exception e)
            {
                return MethodResult<bool>.Fail($"{e}");
            }
        }

        /// <summary>
        /// 真空闪蒸执行
        /// </summary>
        /// <param name="vcdId">真空干燥标识</param>
        /// <param name="time">时间</param>
        /// <param name="Pressure">压力</param>
        public async Task<MethodResult<bool>> VacuumFlashExecute(int vcdId, int time, int Pressure)
        {
            MethodResult<bool> isSuccess = VacuumFlashDoorSwitch(false, vcdId);
            while (true)
            {
                Thread.Sleep(500);
                if (VacuumFlashDoorStateQuery(vcdId, false).Data == true)
                {
                    break;
                }
            }
            isSuccess = VacuumFlashPump(vcdId);
            while (true)
            {
                Thread.Sleep(500);
                if (VacuumFlashVacuumDetection(vcdId, Pressure).Data == true)
                {
                    break;
                }
            }
            await Task.Delay(time * 1000);
            isSuccess = VacuumFlashDecompression(vcdId);
            while (true)
            {
                Thread.Sleep(500);
                if (VacuumFlashVacuumDetection(vcdId, 94000).Data == true)
                {
                    break;
                }
            }
            isSuccess = VacuumFlashDoorSwitch(true, vcdId);
            while (true)
            {
                Thread.Sleep(500);
                if (VacuumFlashDoorStateQuery(vcdId, true).Data == true)
                {
                    break;
                }
            }
            Thread.Sleep(500);
            return MethodResult<bool>.Success(true);
        }
        /// <summary>
        /// 压力检查
        /// </summary>
        /// <param name="readData">读取数据</param>
        public int PressureCheck(byte[] readData)
        {
            string str;
            str = Convert.ToHexString(readData, 0, readData.Length);

            string hex = str.Substring(10, 4) + str.Substring(6, 4);  // 举例：24.6的IEEE 754单精度浮点16进制表示

            byte[] bytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }

            // 如果你的数据是大端（高位在前），并且C#是小端系统，需反转byte数组
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            // 将byte数组转换成float
            float result = BitConverter.ToSingle(bytes, 0);

            if (result <= 10) //str[3]检测1输入口,如果改为str[4]则为检测0输入口，详情见继电器说明文档输入口通讯
            {
                return 1;
            }
            if (result >= 93000)
            {
                return 0;
            }
            return -1;
        }

        /// <summary>
        /// 输入检查
        /// </summary>
        /// <param name="readData">读取数据</param>
        public bool InputCheck(byte[] readData)
        {
            string str;
            if (readData == null) return false;
            str = Convert.ToHexString(readData, 0, readData.Length);
            Console.WriteLine(str);
            int num = Convert.ToInt32(str[7]);
            if (num == 49)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

#endregion



