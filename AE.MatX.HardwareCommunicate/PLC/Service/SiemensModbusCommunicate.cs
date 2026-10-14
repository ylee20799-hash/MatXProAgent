using AE.MatX.Utility;
using AE.MatX.Communicate;
using AE.MatX.Model.Enums;
using AE.MatX.Model.Models;
using AE.MatX.Common.Helper;
using AE.MatX.Model.Interface;
using System.Collections.Concurrent;
using AE.MatX.HardwareCommunicate.PLC.Models;
using AE.MatX.HardwareCommunicate.PLC.Interfaces;

namespace AE.MatX.HardwareCommunicate.PLC.Service
{
    /*****************************************************************************
    ///类名称:    SiemensModbusCommunicate
    ///功能描述:  提供西门子工业通信协议通信的通信操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供西门子工业通信协议通信的通信操作
    /// </summary>
    public class SiemensModbusCommunicate : SiemensPlcCommunicate, ISiemensModbusCommunicate, ISiemensPlcCommunicate
    {
        /// <summary>
        /// 获取或设置接收队列
        /// </summary>
        public BlockingCollection<PlcMessage> ReceiveQueue { get; set; } = new();
        /// <summary>
        /// 获取或设置从站地址
        /// </summary>
        public int SlaveAddress { get; set; } = 1;
        /// <summary>
        /// 保存工业通信协议传输控制协议
        /// </summary>
        private ModbusTcpHelper modbusTcp = new ModbusTcpHelper();
        /// <summary>
        /// 保存工业通信协议同步锁
        /// </summary>
        private readonly object modbusLocker = new object();
        /// <summary>
        /// 初始化西门子工业通信协议通信的新实例
        /// </summary>
        public SiemensModbusCommunicate() : base()
        {
            MinInterval = 20;
        }

        /// <summary>
        /// 设备初始化
        /// </summary>
        protected override void DeviceInit()
        {
            MethodResult<List<IDeviceBase>> result = CommunicateService.Instance.GetDevicesByType(DeviceType.PlcModbus);
            if (result.IsSuccessful)
            {
                PlcDevice = result.Data.FirstOrDefault();
            }
            if (PlcDevice is not null)
            {
                PlcDevice.ReceiveCallback = ReceiveCallback;
                PlcDevice.ConnectFailedCallback = (key, msg) =>
                {
                    MyLogHelper.Device($"连接失败{msg}", $"PlcModbus|{key}", LoggerTypeEnum.Error);
                };
                //PlcDevice.Connect();
                PlcDevice.AutoReConnectStart(5000, (s =>
                {
                    MyLogHelper.Device($"自动重连", $"PlcModbus|{PlcDevice.Key}", LoggerTypeEnum.Error);
                }));
            }
        }
        /// <summary>
        /// 接收数据时的回调
        /// </summary>
        /// <param name="key">加密密钥</param>
        /// <param name="data">数据</param>
        protected override void ReceiveCallback(string key, byte[] data)
        {
            try
            {
                lock (lockerReceive)
                {
                    if (data.Length < 9)
                    {
                        return;
                    }
                    PlcMessage plcMessage = new PlcMessage()
                    {
                        DataBytes = data
                    };
                    if (data[7] <= 4)
                    {
                        ReceiveQueue?.Add(plcMessage);
                    }
                    else
                    {
                        ReceiveAck?.Invoke(plcMessage);
                    }
                    MyLogHelper.Plc($"{key}:{data.ToHexStr()}");
                }
            }
            catch (Exception e)
            {

            }
        }
        /// <summary>
        /// 读取单个寄存器的值
        /// </summary>
        /// <typeparam name="T">返回的数据类型</typeparam>
        /// <param name="registerAddress">寄存器地址</param>
        /// <returns>读取结果</returns>
        public MethodResult<T> ReadRegister<T>(int registerAddress) where T : struct
        {
            try
            {
                lock (modbusLocker)
                {
                    if (ReceiveQueue.Count > 0)
                    {
                        for (int i = 0; i < ReceiveQueue.Count; i++)
                        {
                            ReceiveQueue.TryTake(out _, 100);
                        }
                    }
                    // 根据数据类型确定需要读取的寄存器数量
                    Type type = typeof(T);
                    int registerCount = GetRegisterCount<T>();
                    var bytes = modbusTcp.ReadHoldingRegister_0x03(SlaveAddress, registerAddress, registerCount);
                    PlcMessage plcMessage = new PlcMessage()
                    {
                        DataBytes = bytes,
                    };
                    MethodResult<bool> result = Send(plcMessage);
                    if (result.IsSuccessful)
                    {
                        if (ReceiveQueue.TryTake(out PlcMessage receiveMessage, 5000))
                        {
                            // 1. 去掉 Modbus TCP 报文头（MBAP Header）的 9 个字节
                            byte[] responseData = ExtractResponseData(receiveMessage.DataBytes);

                            if (responseData == null)
                            {
                                return MethodResult<T>.Fail("无效的 Modbus 响应数据");
                            }

                            // 2. 验证数据长度
                            // 响应格式：功能码(1字节) + 字节数(1字节) + 数据(N字节)
                            if (responseData.Length != registerCount * 2)
                            {
                                return MethodResult<T>.Fail($"返回数据长度不足。期望: {2 + registerCount * 2}字节, 实际: {responseData.Length}字节");
                            }

                            // 3. 检查功能码是否正确（0x03）
                            if (receiveMessage.DataBytes[7] != 0x03)
                            {
                                return MethodResult<T>.Fail($"返回的功能码不正确。期望: 0x03, 实际: 0x{responseData[0]:X2}");
                            }
                            // 6. 根据数据类型转换
                            T value = ConvertBytesToValue<T>(responseData);
                            return MethodResult<T>.Success(value);
                        }
                        else
                        {
                            return MethodResult<T>.Fail("没有收到数据或接收超时");
                        }
                    }
                    else
                    {
                        return MethodResult<T>.Fail(result.Msg);
                    }
                }
            }
            catch (Exception e)
            {
                return MethodResult<T>.Fail(e.ToString());
            }
        }

        /// <summary>
        /// 写入注册
        /// </summary>
        /// <param name="registerAddress">注册地址</param>
        /// <param name="value">值</param>
        public async Task<MethodResult<bool>> WriteRegister<T>(int registerAddress, T value) where T : struct
        {
            Type type = typeof(T);
            byte[] valueBytes = null;

            switch (type)
            {
                case Type when type == typeof(float):
                    float floatValue = (float)(object)value;
                    valueBytes = BitConverter.GetBytes(floatValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(double):
                    double doubleValue = (double)(object)value;
                    valueBytes = BitConverter.GetBytes(doubleValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(int):
                    int intValue = (int)(object)value;
                    valueBytes = BitConverter.GetBytes(intValue);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(uint):
                    uint uintValue = (uint)(object)value;
                    valueBytes = BitConverter.GetBytes(uintValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(short):
                    short shortValue = (short)(object)value;
                    valueBytes = BitConverter.GetBytes(shortValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(ushort):
                    ushort ushortValue = (ushort)(object)value;
                    valueBytes = BitConverter.GetBytes(ushortValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(long):
                    long longValue = (long)(object)value;
                    valueBytes = BitConverter.GetBytes(longValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(ulong):
                    ulong ulongValue = (ulong)(object)value;
                    valueBytes = BitConverter.GetBytes(ulongValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                case Type when type == typeof(bool):
                    bool boolValue = (bool)(object)value;
                    valueBytes = BitConverter.GetBytes(boolValue);
                    break;

                case Type when type == typeof(byte):
                    byte byteValue = (byte)(object)value;
                    valueBytes = new byte[] { byteValue };
                    break;

                case Type when type == typeof(sbyte):
                    sbyte sbyteValue = (sbyte)(object)value;
                    valueBytes = new byte[] { (byte)sbyteValue };
                    break;

                case Type when type == typeof(char):
                    char charValue = (char)(object)value;
                    valueBytes = BitConverter.GetBytes(charValue);
                    if (!BitConverter.IsLittleEndian)
                        Array.Reverse(valueBytes);
                    break;

                default:
                    return MethodResult<bool>.Fail($"不支持的类型: {type.Name}");
            }

            if (valueBytes == null || valueBytes.Length == 0)
                return MethodResult<bool>.Fail("无法转换为字节数组");

            try
            {
                // Modbus TCP写入单个寄存器（0x06功能码）
                // 注意：单个寄存器是16位，所以对于大于2字节的数据需要特殊处理
                byte[] bytes = null;

                // 根据数据类型长度决定写入方式
                if (valueBytes.Length <= 2)
                {
                    // 16位及以下数据
                    if (valueBytes.Length == 1)
                    {
                        // 字节扩展为16位
                        var tempBytes = new byte[2] { valueBytes[0], 0x00 };
                        bytes = modbusTcp.WriteSingleRegister_0x06(SlaveAddress, registerAddress, tempBytes);
                    }
                    else if (valueBytes.Length == 2)
                    {
                        bytes = modbusTcp.WriteSingleRegister_0x06(SlaveAddress, registerAddress, valueBytes);
                    }
                }
                else
                {
                    // 大于16位的数据，需要写入多个寄存器
                    // 计算需要多少个寄存器（每个寄存器16位/2字节）
                    int registerCount = (int)Math.Ceiling(valueBytes.Length / 2.0);

                    // 确保字节数组长度是偶数
                    if (valueBytes.Length % 2 != 0)
                    {
                        Array.Resize(ref valueBytes, valueBytes.Length + 1);
                    }

                    // 使用WriteMultipleRegisters_0x10功能码
                    bytes = modbusTcp.WriteMultipleRegister_0x10(SlaveAddress, registerAddress,
                        (ushort)registerCount, valueBytes);
                }

                if (bytes == null || bytes.Length == 0)
                    return MethodResult<bool>.Fail("生成Modbus指令失败");

                PlcMessage plcMessage = new PlcMessage()
                {
                    DataBytes = bytes
                };
                if (valueBytes.Length <= 2)
                    return await SendWithAckAsync(plcMessage);
                else
                {
                    byte[] first12Bytes = plcMessage.DataBytes.Take(12).ToArray();
                    first12Bytes[5] = 0x06;
                    return await SendWithAckAsync(plcMessage, first12Bytes);
                }
            }
            catch (Exception ex)
            {
                return MethodResult<bool>.Fail($"写入寄存器失败: {ex.Message}");
            }
        }

        #region 辅助函数
        /// <summary>
        /// 获取注册数量用于类型
        /// </summary>
        /// <param name="type">类型</param>
        private int GetRegisterCountForType(Type type)
        {
            if (type == typeof(int) || type == typeof(uint) || type == typeof(float))
                return 2;
            if (type == typeof(long) || type == typeof(ulong) || type == typeof(double))
                return 4;
            if (type == typeof(short) || type == typeof(ushort) ||
                type == typeof(bool) || type == typeof(byte) ||
                type == typeof(sbyte) || type == typeof(char))
                return 1;

            return 1;
        }
        /// <summary>
        /// 根据数据类型获取需要的寄存器数量
        /// </summary>
        private int GetRegisterCount<T>() where T : struct
        {
            Type type = typeof(T);

            switch (type)
            {
                case Type when type == typeof(float):
                case Type when type == typeof(int):
                case Type when type == typeof(uint):
                    return 2; // 32位 = 2个寄存器

                case Type when type == typeof(double):
                case Type when type == typeof(long):
                case Type when type == typeof(ulong):
                    return 4; // 64位 = 4个寄存器

                case Type when type == typeof(short):
                case Type when type == typeof(ushort):
                case Type when type == typeof(bool):
                case Type when type == typeof(byte):
                case Type when type == typeof(sbyte):
                case Type when type == typeof(char):
                    return 1; // 16位或以下 = 1个寄存器

                default:
                    // 如果是枚举类型，返回其基础类型的大小
                    if (type.IsEnum)
                    {
                        var underlyingType = Enum.GetUnderlyingType(type);
                        return GetRegisterCountForType(underlyingType);
                    }
                    throw new NotSupportedException($"不支持的类型: {type.Name}");
            }
        }
        /// <summary>
        /// 从 Modbus TCP 响应中提取数据部分（去掉 MBAP 报文头）
        /// </summary>
        /// <param name="fullResponse">完整的 Modbus TCP 响应</param>
        /// <returns>提取的数据部分，如果数据无效则返回 null</returns>
        private byte[] ExtractResponseData(byte[] fullResponse)
        {
            if (fullResponse == null || fullResponse.Length < 9)
            {
                return null; // 无效的响应数据
            }

            // Modbus TCP 报文结构：
            // 字节0-1: 事务标识符
            // 字节2-3: 协议标识符（0x0000）
            // 字节4-5: 长度（包括从站地址到数据）
            // 字节6: 从站地址
            // 字节7-...: PDU（协议数据单元）

            // 验证协议标识符
            if (fullResponse[2] != 0x00 || fullResponse[3] != 0x00)
            {
                return null; // 不是 Modbus TCP 协议
            }

            // 计算数据长度
            int dataLength = fullResponse.Length - 9; // 去掉 9 字节的 MBAP 头部

            if (dataLength <= 0)
            {
                return null; // 没有数据
            }

            // 提取 PDU 部分（从第 7 个字节开始）
            byte[] pduData = new byte[dataLength];
            Array.Copy(fullResponse, 9, pduData, 0, dataLength);

            return pduData;
        }

        /// <summary>
        /// 将字节数组转换为指定类型的值
        /// </summary>
        private T ConvertBytesToValue<T>(byte[] bytes) where T : struct
        {
            Type type = typeof(T);

            // 注意：Modbus 使用大端字节序，需要反转字节数组
            byte[] convertedBytes = bytes;
            if (BitConverter.IsLittleEndian)
            {
                convertedBytes = AdjustByteOrder(bytes, type);
            }
            switch (type)
            {
                case Type when type == typeof(float):
                    float floatValue = BitConverter.ToSingle(convertedBytes, 0);
                    return (T)(object)floatValue;

                case Type when type == typeof(double):
                    double doubleValue = BitConverter.ToDouble(convertedBytes, 0);
                    return (T)(object)doubleValue;

                case Type when type == typeof(int):
                    int intValue = BitConverter.ToInt32(convertedBytes, 0);
                    return (T)(object)intValue;

                case Type when type == typeof(uint):
                    uint uintValue = BitConverter.ToUInt32(convertedBytes, 0);
                    return (T)(object)uintValue;

                case Type when type == typeof(short):
                    short shortValue = BitConverter.ToInt16(convertedBytes, 0);
                    return (T)(object)shortValue;

                case Type when type == typeof(ushort):
                    ushort ushortValue = BitConverter.ToUInt16(convertedBytes, 0);
                    return (T)(object)ushortValue;

                case Type when type == typeof(long):
                    long longValue = BitConverter.ToInt64(convertedBytes, 0);
                    return (T)(object)longValue;

                case Type when type == typeof(ulong):
                    ulong ulongValue = BitConverter.ToUInt64(convertedBytes, 0);
                    return (T)(object)ulongValue;

                case Type when type == typeof(bool):
                    // Modbus 中布尔值：0x0000 = false, 非0 = true
                    bool boolValue = bytes[0] != 0x00 || bytes[1] != 0x00;
                    return (T)(object)boolValue;

                case Type when type == typeof(byte):
                    byte byteValue = bytes[1]; // Modbus 数据：第一个字节是高位，第二个字节是低位
                    return (T)(object)byteValue;

                case Type when type == typeof(sbyte):
                    sbyte sbyteValue = (sbyte)bytes[1];
                    return (T)(object)sbyteValue;

                case Type when type == typeof(char):
                    char charValue = BitConverter.ToChar(convertedBytes, 0);
                    return (T)(object)charValue;

                default:
                    // 处理枚举类型
                    if (type.IsEnum)
                    {
                        var underlyingType = Enum.GetUnderlyingType(type);
                        object underlyingValue = ConvertBytesToUnderlyingType(convertedBytes, underlyingType);
                        return (T)Enum.ToObject(type, underlyingValue);
                    }
                    throw new NotSupportedException($"不支持的类型: {type.Name}");
            }
        }
        /// <summary>
        /// 将字节转换为基础类型值
        /// </summary>
        private object ConvertBytesToUnderlyingType(byte[] bytes, Type underlyingType)
        {
            if (underlyingType == typeof(int))
                return BitConverter.ToInt32(bytes, 0);
            if (underlyingType == typeof(uint))
                return BitConverter.ToUInt32(bytes, 0);
            if (underlyingType == typeof(short))
                return BitConverter.ToInt16(bytes, 0);
            if (underlyingType == typeof(ushort))
                return BitConverter.ToUInt16(bytes, 0);
            if (underlyingType == typeof(byte))
                return bytes[0];
            if (underlyingType == typeof(sbyte))
                return (sbyte)bytes[0];

            throw new NotSupportedException($"不支持的基础类型: {underlyingType.Name}");
        }
        /// <summary>
        /// 调整字节序（从 Modbus 的大端字节序转换为系统的小端字节序）
        /// </summary>
        private byte[] AdjustByteOrder(byte[] bytes, Type type)
        {
            int elementSize = GetTypeSize(type);

            // 如果只需要处理部分字节
            if (bytes.Length > elementSize)
            {
                byte[] trimmedBytes = new byte[elementSize];
                Array.Copy(bytes, trimmedBytes, elementSize);
                bytes = trimmedBytes;
            }

            // Modbus 是大端字节序，需要反转每个数据元素
            byte[] result = new byte[bytes.Length];

            // 按元素大小分组反转
            for (int i = 0; i < bytes.Length; i += elementSize)
            {
                int end = Math.Min(i + elementSize, bytes.Length);
                int len = end - i;

                for (int j = 0; j < len; j++)
                {
                    result[i + j] = bytes[end - 1 - j];
                }
            }

            return result;
        }
        /// <summary>
        /// 获取类型的字节大小
        /// </summary>
        private int GetTypeSize(Type type)
        {
            if (type == typeof(bool) || type == typeof(byte) || type == typeof(sbyte))
                return 1;
            if (type == typeof(short) || type == typeof(ushort) || type == typeof(char))
                return 2;
            if (type == typeof(int) || type == typeof(uint) || type == typeof(float))
                return 4;
            if (type == typeof(long) || type == typeof(ulong) || type == typeof(double))
                return 8;

            return 2; // 默认
        }


        #endregion
    }
}
