using AE.MatX.Utility;
using AE.MatX.Common.DataCenter;

namespace AE.MatX.Common.Helper
{
    /*****************************************************************************
    ///类名称:    CanMessageHelper
    ///功能描述:  提供总线消息辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供总线消息辅助工具的辅助操作
    /// </summary>
    public class CanMessageHelper
    {

        /// <summary>
        /// 获取查找电机ID报文
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] SearchMotor(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x600 + canId;
            return bytes;
        }

        /// <summary>
        /// 获取电机位置报文
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] GetPosition(int canId, out int frameId)
        {
            byte[] bytes;
            if (canId == 28 || canId == 29)
            {
                bytes = new byte[2] { 0x10, 0x00 };
            }
            else
            {
                bytes = new byte[8] { 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            }
            frameId = 0x180 + canId;
            return bytes;
        }

        /// <summary>
        /// 设置电机位置报文
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] SetPosition(int canId, out int frameId, float position, short velocity)
        {
            byte[] bytes =
                ByteHelper.HexStrToByte($"08 00 {position.ToByte().ToHexStr()} {velocity.ToByte().ToHexStr()}");
            frameId = 0x180 + canId;
            return bytes;
        }

        /// <summary>
        /// 电机断电
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] PowerOff(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x60, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x180 + canId;
            return bytes;
        }

        /// <summary>
        /// 电机回零
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] ReturnZero(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x180 + canId;
            return bytes;
        }

        /// <summary>
        /// 确认电机是否回零
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] IsReturnZero(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x0D, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x180 + canId;
            return bytes;
        }

        /// <summary>
        /// 开关刹车
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public static byte[] SwitchBrake(int canId, out int frameId, bool isOpen)
        {
            if (isOpen)
            {
                byte[] bytes = new byte[8] { 0x40, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
            else
            {
                byte[] bytes = new byte[8] { 0x80, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
        }

        /// <summary>
        /// 开关脱枪头磁铁
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public static byte[] SwitchElectromagnet(int canId, out int frameId, bool isOpen)
        {
            if (isOpen)
            {
                byte[] bytes = new byte[4] { 0x06, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
            else
            {
                byte[] bytes = new byte[4] { 0x05, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
        }

        /// <summary>
        /// 开关内部照明灯
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public static byte[] SwitchInternalLamp(int canId, out int frameId, bool isOpen)
        {
            if (isOpen)
            {
                byte[] bytes = new byte[8] { 0x00, 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
            else
            {
                byte[] bytes = new byte[8] { 0x00, 0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
        }

        /// <summary>
        /// 开关蜂鸣器
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public static byte[] SwitchBuzzer(int canId, out int frameId, bool isOpen)
        {
            if (isOpen)
            {
                byte[] bytes = new byte[8] { 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
            else
            {
                byte[] bytes = new byte[8] { 0x20, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
        }

        /// <summary>
        /// 开关运行灯
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="isOpen"></param>
        /// <returns></returns>
        public static byte[] SwitchRunLamp(int canId, out int frameId, bool isOpen)
        {
            if (isOpen)
            {
                byte[] bytes = new byte[8] { 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
            else
            {
                byte[] bytes = new byte[8] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                frameId = 0x180 + canId;
                return bytes;
            }
        }

        /// <summary>
        /// 获取直线电机位置报文
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] LineGetPosition(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x40, 0x64, 0x60, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x600 + canId;
            return bytes;
        }

        /// <summary>
        /// 获取直线电机停止报文
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] LineStop(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x2B, 0x40, 0x60, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x600 + canId;
            return bytes;
        }

        /// <summary>
        /// 设置直线电机位置
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        /// <param name="acceleration">加速度</param>
        /// <param name="deceleration">减速度</param>
        /// <returns></returns>
        public static List<CanMessageInfo> LineSetPosition(int canId, float position, int velocity, int acceleration, int deceleration)
        {
            List<CanMessageInfo> goHomeByteList = new List<CanMessageInfo>();
            var frameId = 0x600 + canId;
            if (canId == 1)
            {
                goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("01 01 00 00 00 00 00 00"), 0));
            }
            else if (canId == 2) { goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("01 02 00 00 00 00 00 00"), 0)); }
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2F 60 60 00 01 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 41 60 00 00 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 00 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 06 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 0F 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"23 7A 60 00 {((int)(position * AppSession.Instance[0].CanContext.P_Ratio)).ToByte().ToHexStr()}"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"23 81 60 00 {(velocity * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"23 83 60 00 {(acceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"23 84 60 00 {(deceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"), frameId));

            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"2B 40 60 00 1F 00 00 00"), frameId));
            return goHomeByteList;
            //List<byte[]> bytesList = new List<byte[]>();
            //bytesList.Add(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"));
            //bytesList.Add(ByteHelper.HexStrToByte("40 41 60 00 00 00 00 00"));
            //bytesList.Add(ByteHelper.HexStrToByte($"23 7A 60 00 {((int)(position * AppSession.Instance[0].CanContext.P_Ratio)).ToByte().ToHexStr()}"));
            //bytesList.Add(ByteHelper.HexStrToByte($"23 81 60 00 {(velocity * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            //bytesList.Add(ByteHelper.HexStrToByte($"23 83 60 00 {(acceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            //bytesList.Add(ByteHelper.HexStrToByte($"23 84 60 00 {(deceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            //bytesList.Add(ByteHelper.HexStrToByte("2B 40 60 00 1F 00 00 00"));
            //frameId = 0x600 + canId;

            //return bytesList;
        }
        /// <summary>
        /// 行设置位置1
        /// </summary>
        /// <param name="canId">总线标识</param>
        /// <param name="frameId">帧标识</param>
        /// <param name="position">位置</param>
        /// <param name="velocity">速度</param>
        /// <param name="acceleration">加速度</param>
        /// <param name="deceleration">减速度</param>
        public static List<byte[]> LineSetPosition1(int canId, out int frameId, float position, int velocity, int acceleration, int deceleration)
        {
            List<byte[]> bytesList = new List<byte[]>();
            bytesList.Add(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"));
            bytesList.Add(ByteHelper.HexStrToByte("40 41 60 00 00 00 00 00"));
            bytesList.Add(ByteHelper.HexStrToByte($"23 7A 60 00 {((int)(position * AppSession.Instance[0].CanContext.P_Ratio)).ToByte().ToHexStr()}"));
            bytesList.Add(ByteHelper.HexStrToByte($"23 81 60 00 {(velocity * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            bytesList.Add(ByteHelper.HexStrToByte($"23 83 60 00 {(acceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            bytesList.Add(ByteHelper.HexStrToByte($"23 84 60 00 {(deceleration * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}"));
            bytesList.Add(ByteHelper.HexStrToByte("2B 40 60 00 1F 00 00 00"));
            frameId = 0x600 + canId;
            return bytesList;
        }
        /// <summary>
        /// 恢复原点
        /// </summary>
        /// <param name="canId"></param>
        /// <returns></returns>
        public static List<LineOriginByteInfo> LineOriginPosition(int canId)
        {
            List<LineOriginByteInfo> originByteInfos = new List<LineOriginByteInfo>();
            var frameId = 0x600 + canId;
            LineOriginByteInfo step1 = new LineOriginByteInfo();
            step1.SetpositionBytes = new List<CanMessageInfo>();
            step1.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"), 0));
            step1.SleepTime = 500;
            originByteInfos.Add(step1);
            LineOriginByteInfo step2 = new LineOriginByteInfo();
            step2.SetpositionBytes = new List<CanMessageInfo>();
            step2.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"), frameId));
            step2.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2F 60 60 00 06 00 00 00"), frameId));
            step2.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 00 00 00 00"), frameId));
            step2.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 06 00 00 00"), frameId));
            step2.SleepTime = 1000;
            originByteInfos.Add(step2);
            LineOriginByteInfo step3 = new LineOriginByteInfo();
            step3.SetpositionBytes = new List<CanMessageInfo>();
            step3.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 0F 00 00 00"), frameId));
            step3.SleepTime = 5000;
            originByteInfos.Add(step3);
            LineOriginByteInfo step4 = new LineOriginByteInfo();
            step4.SetpositionBytes = new List<CanMessageInfo>();
            step4.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2F 98 60 00 03 00 00 00"), frameId));
            step4.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 1F 00 00 00"), frameId));
            step4.SetpositionBytes?.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 90 20 00 00 00 00 00"), frameId));
            step4.SleepTime = 100;
            originByteInfos.Add(step4);
            return originByteInfos;
        }

        /// <summary>
        /// 行前往回原点
        /// </summary>
        /// <param name="canId">总线标识</param>
        public static List<CanMessageInfo> LineGoHome(int canId)
        {
            List<CanMessageInfo> goHomeByteList = new List<CanMessageInfo>();
            var frameId = 0x600 + canId;
            if (canId == 1)
            {
                goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("01 01 00 00 00 00 00 00"), 0));
            }
            else if (canId == 2) { goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("01 02 00 00 00 00 00 00"), 0)); }
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("40 61 60 00 00 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2F 60 60 00 06 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 00 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 06 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2B 40 60 00 0F 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte("2F 98 60 00 03 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"2B 40 60 00 1F 00 00 00"), frameId));
            goHomeByteList.Add(new CanMessageInfo(ByteHelper.HexStrToByte($"40 90 20 00 00 00 00 00"), frameId));
            return goHomeByteList;
        }

        /// <summary>
        /// 打开振荡器
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="hz"></param>
        /// <returns></returns>
        public static byte[] OscillatorOpen(int canId, out int frameId, float hz)
        {
            byte[] bytes =
                ByteHelper.HexStrToByte($"08 00 {hz.ToByte().ToHexStr()} 00 00");
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 停止振荡器
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] OscillatorStop(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 打开振荡器加热
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public static byte[] OscillatorOpenHeat(int canId, out int frameId, float temperature)
        {
            byte[] bytes =
                ByteHelper.HexStrToByte($"10 00 {temperature.ToByte().ToHexStr()} 00 00");
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 停止振荡器加热
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] OscillatorStopHeat(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x10, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 振荡器加紧
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] OscillatorClamping(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 振荡器松开
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] OscillatorRelease(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x200 + canId;
            return bytes;
        }

        /// <summary>
        /// 获取电机状态
        /// </summary>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] GetMotorStatus(out int frameId)
        {
            byte[] bytes = new byte[8] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x80;
            return bytes;
        }

        /// <summary>
        /// 获取是否枪头状态
        /// </summary>
        /// <param name="canId"></param>
        /// <param name="frameId"></param>
        /// <returns></returns>
        public static byte[] IsGetTip(int canId, out int frameId)
        {
            byte[] bytes = new byte[8] { 0x28, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            frameId = 0x180 + canId;
            return bytes;
        }
    }

    /*****************************************************************************
    ///类名称:    LineOriginByteInfo
    ///功能描述:  封装行原点字节信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装行原点字节信息的数据及相关操作
    /// </summary>
    public class LineOriginByteInfo
    {
        /// <summary>
        /// 获取或设置设置位置字节
        /// </summary>
        public List<CanMessageInfo> SetpositionBytes { get; set; }
        /// <summary>
        /// 获取或设置休眠时间
        /// </summary>
        public int SleepTime { get; set; }
    }

    /*****************************************************************************
    ///类名称:    CanMessageInfo
    ///功能描述:  封装总线消息信息的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装总线消息信息的数据及相关操作
    /// </summary>
    public record CanMessageInfo(byte[] bytes, int frameId);

}
