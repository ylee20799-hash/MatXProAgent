using AE.MatX.Utility;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    SerialMessageHelper
    ///功能描述:  提供串口消息辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供串口消息辅助工具的辅助操作
    /// </summary>
    public class SerialMessageHelper
    {

        #region 封膜仪

        /// <summary>
        /// 封膜指令
        /// </summary>
        /// <returns></returns>
        public static byte[] SealingFilmStart()
        {
            byte[] bytes = { 0x01, 0x06, 0x00, 0x10, 0x00, 0x01, 0x49, 0xCF };
            return bytes;
        }
        /// <summary>
        /// 封膜仪开关指令
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        public static byte[] SealingFilmSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x01, 0x06, 0x00, 0x14, 0x00, 0x01, 0x08, 0x0E };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x06, 0x00, 0x14, 0x00, 0x02, 0x48, 0x0F };
                return bytes;
            }
            //01 06 00 10 00 01 49 cf
        }

        /// <summary>
        /// 封膜仪温度设置
        /// </summary>
        /// <param name="temp"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static byte[] SealingFilmTempSet(int temp)
        {
            if (temp < 100 || temp > 200)
                throw new ArgumentOutOfRangeException(nameof(temp), "温度范围应在100到200摄氏度之间。");
            byte[] bytes = { 0x01, 0x06, 0x00, 0x15, (byte)(temp / 256), (byte)(temp % 256) };
            byte[] crcbyte = CrcHelper.CRC16(bytes);
            // 合并 bytes 和 crcbyte
            byte[] result = new byte[bytes.Length + crcbyte.Length];
            Array.Copy(bytes, 0, result, 0, bytes.Length);
            Array.Copy(crcbyte, 0, result, bytes.Length, crcbyte.Length);
            return result;
        }

        /// <summary>
        /// 封膜时间设置
        /// </summary>
        /// <param name="temp"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static byte[] SealingFilmTimeSet(int temp)
        {
            if (temp < 6 || temp > 0)
                throw new ArgumentOutOfRangeException(nameof(temp), "时间范围应在1到5摄氏度之间。");
            byte[] bytes = { 0x01, 0x06, 0x00, 0x18, (byte)(temp / 256), (byte)(temp % 256) };
            byte[] crcbyte = CrcHelper.CRC16(bytes);
            // 合并 bytes 和 crcbyte
            byte[] result = new byte[bytes.Length + crcbyte.Length];
            Array.Copy(bytes, 0, result, 0, bytes.Length);
            Array.Copy(crcbyte, 0, result, bytes.Length, crcbyte.Length);
            return result;
        }

        #endregion

        #region 气吹指令

        /// <summary>
        /// 气吹开关
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// 气吹1 COM12 气吹2 COM11 
        public static byte[] AirBlowingSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x01, 0xff, 0x00, 0xDD, 0xFA };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x0A };
                return bytes;
            }
        }

        #endregion

        #region 拍照灯指令

        /// <summary>
        /// 拍照Top灯开关
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// 拍照灯 COM11
        public static byte[] CameraTopLightSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
                return bytes;
            }
        }
        /// <summary>
        /// 拍照Bottom灯开关
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// 拍照灯 COM11
        public static byte[] CameraBottomLightSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x3A };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xCA };
                return bytes;
            }
        }

        #endregion

        #region 闪蒸仪指令

        /// <summary>
        /// 闪蒸仪开关舱门
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// 闪蒸仪 COM14 vacuum-flash
        public static byte[] VCDDoorSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x17, 0xFF, 0x00, 0x3C, 0x3E };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x18, 0xFF, 0x00, 0x0C, 0x3D };
                return bytes;
            }
        }

        /// <summary>
        /// 闪蒸仪门状态查询
        /// </summary>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        /// 闪蒸仪 COM14
        public static byte[] VCDDoorStateQuery(bool isOpen)
        {
            if (!isOpen)
            {
                byte[] bytes = { 0x01, 0x01, 0xF8, 0x02, 0x00, 0x01, 0x6D, 0x6A };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x01, 0xF8, 0x01, 0x00, 0x01, 0x9D, 0x6A };
                return bytes;
            }
        }

        /// <summary>
        /// 闪蒸仪抽气
        /// </summary>
        /// <returns></returns>
        public static byte[] VCDPump()
        {
            byte[] bytes = { 0x01, 0x05, 0x00, 0x19, 0xFF, 0x00, 0x5D, 0xFD };
            return bytes;
        }

        /// <summary>
        /// 闪蒸仪泄压
        /// </summary>
        /// <returns></returns>
        public static byte[] VCDDecompression()
        {
            byte[] bytes = { 0x01, 0x05, 0x00, 0x1A, 0xFF, 0x00, 0xAD, 0xFD };
            return bytes;
        }

        /// <summary>
        /// 闪蒸仪初始化
        /// </summary>
        /// <returns></returns>
        public static byte[] VCDInitialize()
        {
            byte[] bytes = { 0x01, 0x05, 0x00, 0x04, 0xFF, 0x00, 0xCD, 0xFB };
            return bytes;
        }

        /// <summary>
        /// 闪蒸仪真空检测
        /// </summary>
        /// <returns></returns>
        public static byte[] VCDVacuumDetection()
        {
            byte[] bytes = { 0x01, 0x03, 0x00, 0x9C, 0x00, 0x02, 0x04, 0x25 };
            return bytes;
        }

        /// <summary>
        /// 闪蒸仪温度检测
        /// </summary>
        /// <returns></returns>
        public static byte[] VCDTempDetection()
        {
            byte[] bytes = { 0x01, 0x03, 0x00, 0x7C, 0x00, 0x02, 0x05, 0xD3 };
            return bytes;
        }

        #endregion

        #region 旋涂仪指令

        /// <summary>
        /// 旋涂仪启动
        /// </summary>
        /// <returns></returns>
        public static byte[] SpinCoatStart()
        {
            byte[] bytes = { 0x01, 0x06, 0x01, 0x01, 0x00, 0xFF, 0x99, 0xB6 };
            return bytes;
        }
        /// <summary>
        /// 新建旋涂涂膜启动
        /// </summary>
        public static byte[] NewSpinCoatStart()
        {
            byte[] bytes = { 0x01, 0x05, 0x03, 0x84, 0xFF, 0x00, 0xCC, 0x57 };
            return bytes;
        }
        /// <summary>
        /// 旋涂仪初始化
        /// </summary>
        /// <returns></returns>
        public static byte[] SpinCoatInit()
        {
            byte[] bytes = { 0x01, 0x06, 0x01, 0x02, 0x00, 0x01, 0xE8, 0x36 };
            return bytes;
        }//01 05 03 88 FF 00 0C 54
        /// <summary>
        /// 新建旋涂涂膜初始化
        /// </summary>
        public static byte[] NewSpinCoatInit()
        {
            byte[] bytes = { 0x01, 0x05, 0x03, 0x88, 0xFF, 0x00, 0x0C, 0x54 };
            return bytes;
        }
        /// <summary>
        /// 旋涂仪配方
        /// </summary>
        /// <returns></returns>
        public static byte[] SpinCoatRecipe()
        {
            byte[] bytes = { 0x01, 0x06, 0x01, 0x03, 0x00, 0x01, 0xb9, 0xf6 };
            return bytes;
        }
        /// <summary>
        /// 根据配方序号生成旋涂速度、时间和加速度的寄存器写入指令
        /// </summary>
        /// <param name="index">索引</param>
        public static List<byte[]> NreSpinCoatRecipe(int index)
        {
            byte[] speedbytes;
            byte[] timebytes;
            byte[] accbytes;
            switch (index)
            {// 01 10 17 7A 00 02 04        01 10 17 8E 00 02 04         01 06 17 A2
                case 1:
                    speedbytes = new byte[] { 0x01, 0x10, 0x17, 0x7A, 0x00, 0x02, 0x04 };
                    timebytes = new byte[] { 0x01, 0x10, 0x17, 0x8E, 0x00, 0x02, 0x04 };
                    accbytes = new byte[] { 0x01, 0x06, 0x17, 0xA2 };
                    return new List<byte[]> { speedbytes, timebytes, accbytes };
                case 2:
                    speedbytes = new byte[] { 0x01, 0x10, 0x17, 0x7C, 0x00, 0x02, 0x04 };
                    timebytes = new byte[] { 0x01, 0x10, 0x17, 0x90, 0x00, 0x02, 0x04 };
                    accbytes = new byte[] { 0x01, 0x06, 0x17, 0xA4 };
                    return new List<byte[]> { speedbytes, timebytes, accbytes };
                case 3:
                    speedbytes = new byte[] { 0x01, 0x10, 0x17, 0x7E, 0x00, 0x02, 0x04 };
                    timebytes = new byte[] { 0x01, 0x10, 0x17, 0x92, 0x00, 0x02, 0x04 };
                    accbytes = new byte[] { 0x01, 0x06, 0x17, 0xA6 };
                    return new List<byte[]> { speedbytes, timebytes, accbytes };
                case 4:
                    speedbytes = new byte[] { 0x01, 0x10, 0x17, 0x80, 0x00, 0x02, 0x04 };
                    timebytes = new byte[] { 0x01, 0x10, 0x17, 0x94, 0x00, 0x02, 0x04 };
                    accbytes = new byte[] { 0x01, 0x06, 0x17, 0xA8 };
                    return new List<byte[]> { speedbytes, timebytes, accbytes };
            }
            return null;
        }
        /// <summary>
        /// 旋涂仪正常模式
        /// </summary>
        /// <returns></returns>
        public static byte[] SpinCoaterNormal()
        {
            byte[] bytes = { 0x01, 0x06, 0x01, 0x02, 0x00, 0x02, 0xA8, 0x37 };
            return bytes;
        }

        /// <summary>
        /// 查询旋涂涂膜状态
        /// </summary>
        public static byte[] QuerySpinCoatStates()
        {
            byte[] bytes = { 0x01, 0x03, 0x01, 0x09, 0x00, 0x01, 0x55, 0xF4 };
            return bytes;
        }
        /// <summary>
        /// 新建查询旋涂涂膜状态
        /// </summary>
        public static byte[] NewQuerySpinCoatStates()
        {//01 01 00 66 00 01 1D D5
            byte[] bytes = { 0x01, 0x01, 0x00, 0x66, 0x00, 0x01, 0x1D, 0xD5 };
            return bytes;
        }
        /// <summary>
        /// 判断是否停止
        /// </summary>
        public static byte[] IsStop()
        {
            byte[] bytes = { 0x01, 0x03, 0x02, 0x00, 0x02, 0x39, 0x85 };
            return bytes;
        }
        /// <summary>
        /// 新建是否停止
        /// </summary>
        public static byte[] NewIsStop()
        {
            byte[] bytes = { 0x01, 0x01, 0x01, 0x00, 0x51, 0x88 };
            return bytes;
        }
        #endregion

        #region 真空泵

        #region 氛围真空泵

        /// <summary>
        /// 电磁阀开关指令
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// COM11 开启时必须先开电磁阀再开真空泵，关闭时先关真空泵再关电磁阀
        public static byte[] SolenoidValveSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x02, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xC9 };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x01, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x39 };
                return bytes;
            }
        }
        /// <summary>
        /// 氛围真空泵开关指令
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// COM11 开启时必须先开电磁阀再开真空泵，关闭时先关真空泵再关电磁阀
        public static byte[] AtmoVacuumPumpSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x02, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x09 };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x02, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0xF9 };
                return bytes;
            }
        }
        #endregion

        #region 旋涂仪真空泵

        /// <summary>
        /// 旋涂仪真空泵开关指令
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// COM8、COM10
        public static byte[] SpinVacuumPumpSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x04, 0x05, 0x00, 0x00, 0xFF, 0x00, 0x8C, 0x6F };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x04, 0x05, 0x00, 0x00, 0x00, 0x00, 0xCD, 0x9F };
                return bytes;
            }
        }

        #endregion

        #endregion

        #region 旋涂仪侧吹

        /// <summary>
        /// 旋涂仪侧吹开关指令
        /// </summary>
        /// <param name="TurnOn"></param>
        /// <returns></returns>
        /// COM8、COM10
        public static byte[] SideBlownSwitch(bool TurnOn)
        {
            if (TurnOn)
            {
                byte[] bytes = { 0x04, 0x05, 0x00, 0x01, 0xFF, 0x00, 0xDD, 0xAF };
                return bytes;
            }
            else
            {
                byte[] bytes = { 0x04, 0x05, 0x00, 0x01, 0x00, 0x00, 0x9C, 0x5F };
                return bytes;
            }
        }

        #endregion

    }
}
