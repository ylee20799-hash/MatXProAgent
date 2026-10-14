// See https://aka.ms/new-console-template for more information

using AE.MatX.Model;
using AE.MatX.Utility;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using Microsoft.CodeAnalysis;
using AE.MatX.Model.Interface;
using PLCCommunication.Helper;
using AE.MatX.Service.Register;
using AE.MatX.Common.DataCenter;
using AE.MatX.HardWare.CanDevice;
using AE.MatX.DataAccess.Dal.Services;
using AE.MatX.DataAccess.Dal.IServices;
using AE.MatX.HardwareCommunicate.PLC.Models;
using AE.MatX.HardwareCommunicate.PLC.Service;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;
using AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors;

/*****************************************************************************
///类名称:    Program
///功能描述:  封装程序的数据及程序操作
///创建作者:  许飞龙
///创建时间:  2026-10-14
///修改描述:  补充代码注释
///修改作者:  许飞龙
///修改日期:  2026-10-14
///版权所有(c):四川高熵科技有限公司
*****************************************************************************/
/// <summary>
/// 封装程序的数据及程序操作
/// </summary>
internal class Program
{
    /*****************************************************************************
    ///类名称:    LittleEndianConverter
    ///功能描述:  提供小端字节序转换器的数据转换
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供小端字节序转换器的数据转换
    /// </summary>
    public static class LittleEndianConverter
    {
        /// <summary>
        /// 将一个整数值转换为表示小端序24位有符号整数的3字节数组
        /// </summary>
        /// <param name="value">要转换的整数值必须在int24范围内 (-8,388,608 到 8,388,607)</param>
        /// <returns>包含3个字节的小端序数组</returns>
        /// <exception cref="ArgumentOutOfRangeException">如果值超出int24范围</exception>
        public static byte[] IntToLittleEndianInt24(int value)
        {
            // 检查值是否在24位有符号整数的范围内
            if (value < -8388608 || value > 8388607) // -2^23 到 2^23 - 1
            {
                throw new ArgumentOutOfRangeException(nameof(value),
                    $"值 {value} 超出24位有符号整数范围 (-8,388,608 到 8,388,607)。");
            }

            byte[] bytes = new byte[3];
            bytes[0] = (byte)(value & 0xFF);         // 低字节 (LSB)
            bytes[1] = (byte)((value >> 8) & 0xFF);  // 中字节
            bytes[2] = (byte)((value >> 16) & 0xFF); // 高字节 (MSB of the 24 bits)
                                                     // 注意: value >> 24 及更高位被丢弃，因为我们只取24位
            return bytes;
        }

        /// <summary>
        /// 将一个整数值转换为表示小端序32位有符号整数的4字节数组
        /// </summary>
        /// <param name="value">要转换的整数值</param>
        /// <returns>包含4个字节的小端序数组</returns>
        public static byte[] IntToLittleEndianInt32(int value)
        {
            byte[] bytes = new byte[4];
            bytes[0] = (byte)(value & 0xFF);         // 低字节 (LSB)
            bytes[1] = (byte)((value >> 8) & 0xFF);  // 第2字节
            bytes[2] = (byte)((value >> 16) & 0xFF); // 第3字节
            bytes[3] = (byte)((value >> 24) & 0xFF); // 高字节 (MSB)
            return bytes;
        }

        /// <summary>
        /// 将表示小端序24位有符号整数的3字节数组转换回 int 值
        /// </summary>
        /// <param name="bytes">包含3个字节的小端序数组</param>
        /// <param name="startIndex">字节数组中的起始索引（默认为0）</param>
        /// <returns>转换得到的 int 值</returns>
        /// <exception cref="ArgumentNullException">如果 bytes 为 null</exception>
        /// <exception cref="ArgumentException">如果 bytes 长度不足3字节或 startIndex 无效</exception>
        public static int LittleEndianInt24ToInt(byte[] bytes, int startIndex = 0)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));
            if (startIndex < 0 || startIndex + 2 >= bytes.Length)
                throw new ArgumentException($"需要从索引 {startIndex} 开始的至少3个字节。", nameof(bytes));

            // 读取3个字节并组合成32位整数 (小端序)
            int value = bytes[startIndex] | (bytes[startIndex + 1] << 8) | (bytes[startIndex + 2] << 16);

            // 关键：符号扩展
            // 如果最高位(第23位)是1，说明原int24是负数，需要将int的高8位也置为1
            if ((value & 0x800000) != 0) // 0x800000 是 1 << 23
            {
                value |= unchecked((int)0xFF000000); // 将高8位设置为1 (0xFF000000 是 -16777216)
            }

            return value;
        }

        /// <summary>
        /// 将表示小端序32位有符号整数的4字节数组转换回 int 值
        /// </summary>
        /// <param name="bytes">包含4个字节的小端序数组</param>
        /// <param name="startIndex">字节数组中的起始索引（默认为0）</param>
        /// <returns>转换得到的 int 值</returns>
        /// <exception cref="ArgumentNullException">如果 bytes 为 null</exception>
        /// <exception cref="ArgumentException">如果 bytes 长度不足4字节或 startIndex 无效</exception>
        public static int LittleEndianInt32ToInt(byte[] bytes, int startIndex = 0)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));
            if (startIndex < 0 || startIndex + 3 >= bytes.Length)
                throw new ArgumentException($"需要从索引 {startIndex} 开始的至少4个字节。", nameof(bytes));

            // 读取4个字节并组合成32位整数 (小端序)
            return bytes[startIndex] |
                   (bytes[startIndex + 1] << 8) |
                   (bytes[startIndex + 2] << 16) |
                   (bytes[startIndex + 3] << 24);
        }

        // --- 辅助方法：将字节数组格式化为十六进制字符串以便查看 ---
        /// <summary>
        /// 字节数组目标十六进制字符串
        /// </summary>
        /// <param name="bytes">字节</param>
        public static string ByteArrayToHexString(byte[] bytes)
        {
            if (bytes == null) return "null";
            return "0x" + BitConverter.ToString(bytes).Replace("-", " 0x");
        }
    }
    /// <summary>
    /// 获取电机字节
    /// </summary>
    /// <param name="position">位置</param>
    /// <param name="velocity">速度</param>
    public static byte[] GetMotorByte(float position, int velocity)
    {
        string hex = $"{((short)32).ToByte(false).ToHexStr()} {position.ToByte(false).ToHexStr()} {velocity.ToByte(false).ToHexStr()}";
        Console.WriteLine(hex);
        return ByteHelper.HexStrToByte(hex);
    }
    /*****************************************************************************
    ///类名称:    Class1
    ///功能描述:  封装类别1的数据及相关操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 封装类别1的数据及相关操作
    /// </summary>
    public class Class1
    {
        /// <summary>
        /// 获取或设置横向
        /// </summary>
        public int X { get; set; }

    }
    /// <summary>
    /// 主流程
    /// </summary>
    /// <param name="args">事件参数</param>
    private static void Main(string[] args)
    {
        //Class1 c1 = new Class1();
        //Class1 c2 = c1;
        //c1.X = 1;
        //c2.X = 2;

        //Console.WriteLine(c1.X);
        //Console.WriteLine(c2.X);

        //int i = 1;
        //int j = 2;
        //j = i;
        //j = 3;

        //GetMotorByte(156.54f, 20);
        //SiemensPLCHelper siemensPlcHelper = new SiemensPLCHelper("127.0.0.1");
        //siemensPlcHelper.ConnectAsync().Wait();

        //Task task123 = new Task((() =>
        //{
        //    for (int i = 0; i < 100; i++)
        //    {
        //        Console.WriteLine(i);
        //        Thread.Sleep(1000);
        //    }
        //}));
        //task123.Start();
        //Thread.Sleep(5000);
        //RegisterService registerService = new RegisterService();
        //registerService.MainInitialize();

        //var device1 = new DeviceServer();
        //var device2 = new DeviceServer();
        ////DelegateCenter.SwitchInstanceFunc?.Invoke("2");
        //var deviceEntities1 = device1.GetList();
        //var deviceEntities2 = device2.GetList();
        //ISiemensPlcCommunicate siemensPlcCommunicate = new SiemensPlcCommunicate();
        //Task.Run((() =>
        //{
        //    MethodResult<bool> sendWithAck = siemensPlcCommunicate.SendWithAckAsync(new PlcMessage
        //    {
        //        DataBytes = "aaa".ToByte()
        //    }, 10000).Result;
        //    Console.WriteLine(sendWithAck.Data);
        //}));
        //Task.Run((() =>
        //{
        //    MethodResult<bool> sendWithAck = siemensPlcCommunicate.SendWithAckAsync(new PlcMessage
        //    {
        //        DataBytes = "bbb".ToByte()
        //    }, 10000).Result;
        //    Console.WriteLine(sendWithAck.Data);
        //}));
        //Task.Run((() =>
        //{
        //    MethodResult<bool> sendWithAck = siemensPlcCommunicate.SendWithAckAsync(new PlcMessage
        //    {
        //        DataBytes = "ccc".ToByte()
        //    }, 10000).Result;
        //    Console.WriteLine(sendWithAck.Data);
        //}));
        ISiemensModbusCommunicate siemensModbus = new SiemensModbusCommunicate();
        //Console.WriteLine(siemensModbus.ReadRegister<int>(0));
        //MethodResult<bool> methodResult = siemensModbus.WriteRegister(0, (Int16)255).GetAwaiter().GetResult();
        //Console.WriteLine(methodResult.Data);
        //Console.WriteLine(siemensModbus.ReadRegister<int>(0));
        string sql = "server = 127.0.0.1; uid = root; pwd = 111111; database = mixdb;SslMode=Required;charset=utf8mb4;";
        string encryptWithPassword = sql.EncryptWithPassword("d41d8cd98f00b204e9800998ecf8427e");
        Console.WriteLine(encryptWithPassword);
        string slatHex = "31 CB C8 57 9F 35 C7 1D A6 BA F8 DC 98 B1 70 43";
        string ivHex = "7D 94 50 C8 83 0D 29 72 FC B1 E0 EC 76 D2 1A 39";
        string d =
            "rrdzGRI5DpIhZiOm1flJ02bGp4KmnMUgkkR5ijZDyqfsTGfTOsI44F2UVJ0tEYhh68iju+Gfip+V9aEkVKdwV/HBOoqtDDd5EqA99xrouxw=";
        ;
        Console.WriteLine(encryptWithPassword.DecryptWithPassword("d41d8cd98f00b204e9800998ecf8427e", ByteHelper.HexStrToByte(slatHex), ByteHelper.HexStrToByte(ivHex)));
        //DeviceFactory factory = new DeviceFactory();
        //IAirBlowingDevice airBlowingDevice = factory.CreateDevice<IAirBlowingDevice>("ss");
 
        //RegisterService registerService = new RegisterService();
        //registerService.MainInitialize();
        var testCases = new[]
        {  "a % 2 == @",
            "a % 2 ==",
            "a % 2 =",
            "a % 2 ==0",
            "a + b",              // 有效
            "x1 * 3.14",         // 有效
            "total - count",      // 有效
            "(a + b) * c",       // 有效
            "price * (1 + tax)", // 有效
            "a && b || c",       // 有效
            "a == b",            // 有效
            "a >= 5",            // 有效
            "a++",               // 无效(但当前模式会匹配)
            "a $ b",             // 无效
            "123abc",            // 无效
            "func()",            // 无效
            "a + ",              // 无效(不完整)
                       // 无效(不完整)
                      // 无效(不完整)
            " + b"               // 无效(不完整)
        };

        //foreach (var test in testCases)
        //{
        //    Console.WriteLine($"'{test}': {ConditionValidator.IsValidIfCondition(test)}");
        //}

        //Task task = new Task(() =>
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        Console.WriteLine(i);
        //        Thread.Sleep(500);
        //    }
        //});
        //task.Start();
        //Thread.Sleep(500);
        //if (task.Status != TaskStatus.Running)
        //{
        //    task.Start();
        //    task.Wait();
        //}
        //else
        //{
        //    task.Wait();
        //}
        // var ds = GripperService.GetFirstGlassCoordinate("WaitArea1");
        //var ds = GripperService.GetCoordinate("WaitArea1","glass",7);
        //AreaTypes areaTypes=new AreaTypes();
        //List<AreaTypesEntity> canDeviceEntities = areaTypes.GetList();
        //MotorBase motorBase = new MotorBase(20);
        //MethodResult<float> motorPosition = motorBase.GetMotorPosition();
        //OscillationController oscillationController = new OscillationController();
        //IOscillationDevice oscillationDevice = oscillationController[0];

        //MethodResult<OscillationStatusInfo> result = oscillationDevice.GetStatus();
        //if (result.IsSuccessful)
        //{
        //    Console.WriteLine(result.Data.ToJson());
        //}

        //var r = oscillationDevice.Clamping();
        //r = oscillationDevice.Open(10);
        //r = oscillationDevice.StartHeat(30);
        //r = oscillationDevice.Stop();
        //r = oscillationDevice.StopHeat();
        //r = oscillationDevice.Release();
        //ISubAreaParameter pipettingCoordinate = new SubAreaParameter();
        //List<SubAreaParameterEntity> list = pipettingCoordinate.GetList();
        //list[0].GetXYFromPoint(96, out float xOffset, out float yOffset);
        //Console.WriteLine($"{325.1 + xOffset:F2}/{423.8} {77.3 + yOffset:F2}/{139.8}");
        //list[3].GetXYFromPoint(96, out xOffset, out yOffset);
        //Console.WriteLine($"{175.1 + xOffset:F2}/{273.7} {77.1 + yOffset:F2}/{140.9}");
        //list[4].GetXYFromPoint(6, out xOffset, out yOffset);
        //Console.WriteLine($"{333.7 + xOffset:F2}/{413.9} {184 + yOffset:F2}/{223.4}");
        //list[5].GetXYFromPoint(15, out xOffset, out yOffset);
        //Console.WriteLine($"{323.1 + xOffset:F2}/{422.3} {269.8 + yOffset:F2}/{327.8}");
        //ILiquidDevice liquidDevice = new LiquidDevice();
        //HashSet<int> ps = new();
        ////假设原点都在409
        ////所以移动到409
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[0]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[1]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[2]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[3]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[4]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[5]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[6]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[7]);


        //liquidDevice.YAxis(ps, 68.3f, 50);

        ////后3个点位移动到180 移动成功
        //ps.Clear();
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[5]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[6]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[7]);
        //liquidDevice.YAxis(ps, 150, 50);

        ////全部移动到180 移动成功
        //ps.Clear();
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[0]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[1]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[2]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[3]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[4]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[5]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[6]);
        //ps.Add(AppSession.Instance[0].CanContext.LiquidCanIdY[7]);
        //liquidDevice.YAxis(ps, 180, 50);

        //MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.AirBlow);
        //if (result.IsSuccessful)
        {
            //var com = result.Data.FirstOrDefault(d => (d as SerialService)?.PortName == "COM11");
            //com.ReceiveCallback = (key, data) =>
            //{
            //    Console.WriteLine($"{key}-data:{ByteHelper.BytesToString(data)}");
            //};
            //com.Connect();
            //com.Send("test123");
            //var zlgCan = result.Data.First();
            //zlgCan.ReceiveCallback = (key, data) =>
            //{
            //    Console.WriteLine($"id:{ByteHelper.ByteToHexStr(int.Parse(key).ToByte(false))}data{ByteHelper.ByteToHexStr(data)}");
            //};
            //bool connect = zlgCan.Connect();
            //if (connect)
            {
                //byte[] bytes = CanMessageHelper.SwitchInternalLamp(60, out int frameId, true);
                //zlgCan.Send(bytes, frameId.ToString());
                //bytes = CanMessageHelper.SwitchRunLamp(60, out frameId, true);
                //zlgCan.Send(bytes, frameId.ToString());
                //bytes = CanMessageHelper.SwitchBuzzer(60, out frameId, true);
                //zlgCan.Send(bytes, frameId.ToString());
                #region 
                //zlgCan.Send("40 64 60 00 00 00 00 00", $"{0x600 + 1}");
                //var b = bufferBlocking.TryTake(out byte[]? data, 300);
                //if (b)
                //{
                //    data ??= new byte[8];
                //    int bitToInt32 = ByteHelper.BitToInt32(data.SubArray(data.Length - 4, data.Length));
                //    Console.WriteLine($"{bitToInt32 / (float)12000:F2}");

                //zlgCan.Send("01 01 00 00 00 00 00 00", "0");
                //Thread.Sleep(500);
                //zlgCan.Send("40 61 60 00 00 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("2F 60 60 00 06 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("2B 40 60 00 00 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("2B 40 60 00 06 00 00 00", $"{0x600 + 1}");
                //Thread.Sleep(1000);
                //zlgCan.Send("2B 40 60 00 0F 00 00 00", $"{0x600 + 1}");
                //Thread.Sleep(5000);
                //zlgCan.Send("2F 98 60 00 03 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("2B 40 60 00 1F 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("40 90 20 00 00 00 00 00", $"{0x600 + 1}");
                ////var b = bufferBlocking.TryTake(out byte[]? data, 300);

                //zlgCan.Send("40 61 60 00 00 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send("40 41 60 00 00 00 00 00", $"{0x600 + 1}");
                //zlgCan.Send($"23 7A 60 00 {(100 * AppSession.Instance[0].CanContext.P_Ratio).ToByte().ToHexStr()}", $"{0x600 + 1}");
                //zlgCan.Send($"23 81 60 00 {(10 * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}", $"{0x600 + 1}");
                //zlgCan.Send($"23 83 60 00 {(5 * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}", $"{0x600 + 1}");
                //zlgCan.Send($"23 84 60 00 {(5 * AppSession.Instance[0].CanContext.S_Ratio).ToByte().ToHexStr()}", $"{0x600 + 1}");
                //zlgCan.Send("2B 40 60 00 1F 00 00 00", $"{0x600 + 1}");
                #endregion
            }
        }
        //string hexStr = CanMessageHelper.SetPosition(21, out int frameId, (float)10.1, 1000).ToHexStr();
        //BlockingCollection<byte[]> bufferBlocking = new BlockingCollection<byte[]>();


        Console.ReadKey();
    }
}
