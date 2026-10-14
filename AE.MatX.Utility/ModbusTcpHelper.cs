using System.Net;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    ModbusTcpHelper
    ///功能描述:  提供工业通信协议传输控制协议辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供工业通信协议传输控制协议辅助工具的辅助操作
    /// </summary>
    public class ModbusTcpHelper
    {
        #region 属性

        /// <summary>
        /// 字节顺序模式 (默认为大端序)
        /// true: 大端序 (Big Endian) - 网络字节序
        /// false: 小端序 (Little Endian) - 主机字节序
        /// </summary>
        public bool IsBigEndian { get; set; } = true;

        #endregion

        #region 报文序号

        /// <summary>
        /// 获取或设置头部
        /// </summary>
        private ushort _head { get; set; } = 0;

        /// <summary>
        /// 保存对象
        /// </summary>
        private object OBJ = 0;

        //报文号从1开始递增到65530后，再复位至1重新计数
        /// <summary>
        /// 头部
        /// </summary>
        private byte[] head()
        {
            lock (OBJ)
            {
                if (_head >= 65530)
                {
                    _head = 0;
                }

                _head++;

                var bytes = BitConverter.GetBytes(_head);
                return IsBigEndian ? bytes.Reverse().ToArray() : bytes;
            }
        }

        #endregion

        #region MBAP报文头

        /// <summary>
        /// MBAP报文头1-2字节，报文序号
        /// </summary>
        private byte[] Head { get; set; } = { 0x00, 0x00 };

        /// <summary>
        /// MBAP报文头5-6字节，从第7字节(含第7字节)至报文结束总共长度
        /// </summary>
        private byte[] MBAPTotalLength { get; set; } = { 0x00, 0x00 };

        /// <summary>
        /// MBAP报文第7字节：从站地址(站号/点名)
        /// </summary>
        private byte slaveAddress { get; set; } = 0x00;

        /// <summary>
        /// MBAP报文头
        /// </summary>
        private byte[] MBAP
        {
            get
            {
                byte[] _MBAP = new byte[7] { 0, 0, 0, 0, 0, 0, 0 };
                Array.Copy(Head, 0, _MBAP, 0, 2);
                Array.Copy(MBAPTotalLength, 0, _MBAP, 4, 2);
                _MBAP[6] = slaveAddress;
                return _MBAP;
            }
        }

        #endregion

        #region 辅助方法

        /// <summary>
        /// 根据端序设置转换字节数组
        /// </summary>
        private byte[] GetBytes(ushort value)
        {
            var bytes = BitConverter.GetBytes(value);
            return IsBigEndian ? bytes.Reverse().ToArray() : bytes;
        }

        /// <summary>
        /// 根据端序设置转换字节数组
        /// </summary>
        private byte[] GetBytes(short value)
        {
            var bytes = BitConverter.GetBytes(value);
            return IsBigEndian ? bytes.Reverse().ToArray() : bytes;
        }

        /// <summary>
        /// 根据端序设置转换回ushort
        /// </summary>
        private ushort ToUInt16(byte[] bytes, int startIndex = 0)
        {
            if (bytes == null || bytes.Length < startIndex + 2)
                throw new ArgumentException("字节数组长度不足");

            byte[] temp = new byte[2];
            Array.Copy(bytes, startIndex, temp, 0, 2);

            if (IsBigEndian != BitConverter.IsLittleEndian)
            {
                Array.Reverse(temp);
            }

            return BitConverter.ToUInt16(temp, 0);
        }

        #endregion

        #region 读取线圈，功能码0x01

        /// <summary>
        /// 读取线圈命令行，功能码0x01
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="NumberOfPoints">线圈数量</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x01命令行</returns>
        public byte[] ReadCoilStatus_0x01(int SlaveAddress, int StartAddress, int NumberOfPoints, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //数量限制
                if (NumberOfPoints > 2000)
                {
                    throw new Exception("读取线圈数量不能超过2000");
                }

                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //线圈起始地址，读取长度
                byte[] start = GetBytes((ushort)StartAddress);
                byte[] length = GetBytes((ushort)NumberOfPoints);

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x01; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(length, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x01", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 读取离散量，功能码0x02

        /// <summary>
        /// 读取离散量命令行，功能码0x02
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="NumberOfPoints">线圈数量</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x02命令行</returns>
        public byte[] ReadInputStatus_0x02(int SlaveAddress, int StartAddress, int NumberOfPoints, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //数量限制
                if (NumberOfPoints > 2000)
                {
                    throw new Exception("读取离散量不能超过2000");
                }

                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //离散量起始地址，读取长度
                byte[] start = GetBytes((ushort)StartAddress);
                byte[] length = GetBytes((ushort)NumberOfPoints);

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x02; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(length, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x02", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 读取保持寄存器，功能码0x03

        /// <summary>
        /// 读取保持寄存器命令行，功能码0x03
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="NumberOfPoints">寄存器数量</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x03命令行</returns>
        public byte[] ReadHoldingRegister_0x03(int SlaveAddress, int StartAddress, int NumberOfPoints, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //数量限制
                if (NumberOfPoints > 125)
                {
                    throw new Exception("读取保持寄存器数量不能超过125");
                }

                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //保持寄存器起始地址，读取长度
                byte[] start = GetBytes((ushort)StartAddress);
                byte[] length = GetBytes((ushort)NumberOfPoints);

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x03; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(length, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x03", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 读取输入寄存器，功能码0x04

        /// <summary>
        /// 读取输入寄存器命令行，功能码0x04
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="NumberOfPoints">寄存器数量</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x04命令行</returns>
        public byte[] ReadInputRegister_0x04(int SlaveAddress, int StartAddress, int NumberOfPoints, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //数量限制
                if (NumberOfPoints > 125)
                {
                    throw new Exception("读取输入寄存器数量不能超过125");
                }

                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //输入寄存器起始地址，读取长度
                byte[] start = GetBytes((ushort)StartAddress);
                byte[] length = GetBytes((ushort)NumberOfPoints);

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x04; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(length, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x04", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 写单个线圈，功能码0x05

        /// <summary>
        /// 写单个线圈命令行，功能码0x05
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="Switch">线圈的值</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x05命令行</returns>
        public byte[] WriteSingleCoil_0x05(int SlaveAddress, int StartAddress, bool Switch, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //单个线圈起始地址
                byte[] start = GetBytes((ushort)StartAddress);
                //单个线圈写入的值
                byte[] power = new byte[2];
                //如果线圈写入开，则为0xFF00
                if (Switch)
                {
                    power = IsBigEndian ? new byte[2] { 0xFF, 0x00 } : new byte[2] { 0x00, 0xFF };
                }

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x05; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(power, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x05", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 写单个保持寄存器，功能码0x06

        /// <summary>
        /// 写单个保持寄存器命令行，功能码0x06
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="Values">单个保持寄存器值(16位)</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x06命令行</returns>
        public byte[] WriteSingleRegister_0x06(int SlaveAddress, int StartAddress, byte[] Values, int id = -40000)
        {
            //命令行
            byte[] command = new byte[12];

            try
            {
                //数量限制
                if (Values.Length != 2)
                {
                    throw new Exception("写单个保持寄存器的值必须是16位");
                }

                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //保持寄存器起始地址
                byte[] start = GetBytes((ushort)StartAddress);

                //根据端序处理值
                byte[] values = new byte[2];
                if (IsBigEndian)
                {
                    values[0] = Values[1];
                    values[1] = Values[0];
                }
                else
                {
                    values[0] = Values[0];
                    values[1] = Values[1];
                }

                //命令行加载报文头
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x06; //功能码

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2);
                //命令行加载读取数量
                Array.Copy(values, 0, command, 10, 2);
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x06", ex, null, null);
            }

            return command;
        }

        /// <summary>
        /// 写单个保持寄存器（重载版本，支持ushort值）
        /// </summary>
        public byte[] WriteSingleRegister_0x06(int SlaveAddress, int StartAddress, ushort value, int id = -40000)
        {
            var bytes = BitConverter.GetBytes(value);
            if (IsBigEndian)
            {
                Array.Reverse(bytes);
            }
            return WriteSingleRegister_0x06(SlaveAddress, StartAddress, bytes, id);
        }

        #endregion

        #region 写多个线圈，功能码0x0F

        /// <summary>
        /// 写多个线圈，功能码0x0F，数值是从低到高的bool的List序列
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="data">线圈写入数值(bool表示)，从低位到高位的List序列</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x0F命令行</returns>
        public byte[] WriteMultipleCoil_0x0F(int SlaveAddress, int StartAddress, List<bool> data, int id = -40000)
        {
            if (data.Count > 1968)
            {
                throw new Exception("写多个线圈的数量最多为246个(1968位)");
            }

            //线圈数值长度(按字节算),报文【第13个字节(索引12)】
            byte dataByteCount = Convert.ToByte(Math.Ceiling((double)data.Count / 8));
            //命令行
            byte[] command = new byte[13 + dataByteCount];

            try
            {
                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //保持寄存器起始地址
                byte[] start = GetBytes((ushort)StartAddress);

                //命令行加载报文头【1-7字节】
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x0F; //功能码【第8字节】

                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2); //【9-10字节】

                //线圈数值长度(接位数算)，报文【第11，12字节(索引10，11)】
                byte[] dataNumCount = GetBytes((ushort)data.Count);
                //命令行加载线圈数值数量(按位数算)
                Array.Copy(dataNumCount, 0, command, 10, 2); //【11-12字节】
                                                             //命令行加载线圈数值长度(按字节算)【13字节】
                command[12] = dataByteCount;

                //**线圈数据转换成字节表示
                int mod = data.Count % 8; //data数值放在最后一个字节里，总共有多少位
                byte[] dataValues = new byte[dataByteCount]; //data数据所用的字节

                for (int i = 0; i < dataByteCount; i++) //data数值分配到每个字节
                {
                    //最后一个字节分配的data不满8位
                    if (mod != 0 && i == dataByteCount - 1)
                    {
                        for (int j = 0; j < mod; j++)
                        {
                            if (data[8 * i + j])
                            {
                                dataValues[i] = (byte)(dataValues[i] | (1 << j));
                            }
                        }
                    }
                    else //data数值正好能分配到每个字节，即data的最后8位正好能满一个字节
                    {
                        for (int j = 0; j < 8; j++)
                        {
                            if (data[8 * i + j])
                            {
                                dataValues[i] = (byte)(dataValues[i] | (1 << j));
                            }
                        }
                    }
                }

                //将data数值加载到命令行中
                Array.Copy(dataValues, 0, command, 13, dataByteCount); //【14-dataByteCount字节】
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x0F", ex, null, null);
            }

            return command;
        }

        #endregion

        #region 写多个保持寄存器，功能码0x10

        /// <summary>
        /// 写多个保持寄存器命令行，功能码0x10，数值是单个16位寄存器byte[2]的List序列
        /// </summary>
        /// <param name="SlaveAddress">从站地址(站点)</param>
        /// <param name="StartAddress">开始地址</param>
        /// <param name="data">单个保持寄存器值的List序列</param>
        /// <param name="id">MBAP报文头(事务元标识符)【1-2字节】，默认自动进行增量编号</param>
        /// <returns>0x10命令行</returns>
        public byte[] WriteMultipleRegister_0x10(int SlaveAddress, int StartAddress, List<byte[]> data, int id = -40000)
        {
            if (data.Count > 120)
            {
                throw new Exception("写多个保持寄存器的数量最多为120个");
            }

            if (data.Where(u => u.Length != 2).Count() > 0)
            {
                throw new Exception("写多个保持寄存器的数值中含有不是16位的值");
            }

            //保持寄存器数值长度，每个数值是2个字节【第13个字节，索引是12】
            byte dataByteCount = Convert.ToByte(data.Count * 2);
            //命令行
            byte[] command = new byte[13 + dataByteCount];

            try
            {
                //MBAP报文头组合
                if (id == -40000)
                {
                    Head = head();
                }
                else
                {
                    Head = GetBytes((ushort)id);
                }

                MBAPTotalLength = GetBytes((ushort)(command.Length - 6));
                slaveAddress = Convert.ToByte(SlaveAddress);

                //命令行加载报文头【1-7字节】
                Array.Copy(MBAP, 0, command, 0, 7);

                //功能码
                command[7] = 0x10; //功能码【第8字节】

                //保持寄存器起始地址
                byte[] start = GetBytes((ushort)StartAddress);
                //命令行加载起始地址
                Array.Copy(start, 0, command, 8, 2); //【9-10字节】

                //保持寄存器数值数量，报文【第11，12字节(索引10，11)】
                byte[] dataNumCount = GetBytes((ushort)data.Count);
                //命令行加载保持寄存器数值数量
                Array.Copy(dataNumCount, 0, command, 10, 2); //【11-12字节】
                                                             //命令行加载保持寄存器数值长度(按字节算)【13字节】
                command[12] = dataByteCount;

                //data数值加载到命令行（根据端序处理每个寄存器值）
                for (int i = 0; i < data.Count; i++)
                {
                    byte[] registerValue = new byte[2];
                    if (IsBigEndian)
                    {
                        registerValue[0] = data[i][1];
                        registerValue[1] = data[i][0];
                    }
                    else
                    {
                        registerValue[0] = data[i][0];
                        registerValue[1] = data[i][1];
                    }
                    Array.Copy(registerValue, 0, command, 13 + 2 * i, 2);
                }
            }
            catch (Exception ex)
            {
                ModbusException?.BeginInvoke("功能码0x10", ex, null, null);
            }

            return command;
        }

        /// <summary>
        /// 写多个保持寄存器（适配 byte[] 参数版本）
        /// </summary>
        public byte[] WriteMultipleRegister_0x10(int SlaveAddress, int StartAddress, ushort registerCount, byte[] valueBytes, int id = -40000)
        {
            // 验证参数
            if (registerCount > 120)
            {
                throw new Exception("写多个保持寄存器的数量最多为120个");
            }

            if (valueBytes == null || valueBytes.Length == 0)
            {
                throw new ArgumentException("值字节数组不能为空");
            }

            // 验证字节数组长度是否匹配寄存器数量（每个寄存器2字节）
            int expectedByteLength = registerCount * 2;
            if (valueBytes.Length != expectedByteLength)
            {
                throw new Exception($"字节数组长度不匹配。期望长度：{expectedByteLength}，实际长度：{valueBytes.Length}");
            }

            // 将 byte[] 转换为 List<byte[]>（每个寄存器一个 byte[2]）
            List<byte[]> dataList = new List<byte[]>();
            if (IsBigEndian)
            {
                Array.Reverse(valueBytes);
            }
            for (int i = 0; i < valueBytes.Length; i += 2)
            {
                // 每个寄存器取2个字节
                byte[] registerValue = new byte[2];

                if (IsBigEndian)
                {
                    // 大端序：高位在前
                    registerValue[0] = valueBytes[i + 1];
                    registerValue[1] = valueBytes[i];
                }
                else
                {
                    // 小端序：低位在前
                    registerValue[0] = valueBytes[i];
                    registerValue[1] = valueBytes[i + 1];
                }

                dataList.Add(registerValue);
            }

            // 调用原始方法
            return WriteMultipleRegister_0x10(SlaveAddress, StartAddress, dataList, id);
        }

        /// <summary>
        /// 写多个保持寄存器（重载版本，支持ushort数组）
        /// </summary>
        public byte[] WriteMultipleRegister_0x10(int SlaveAddress, int StartAddress, ushort[] values, int id = -40000)
        {
            List<byte[]> dataList = new List<byte[]>();

            foreach (var value in values)
            {
                var bytes = BitConverter.GetBytes(value);
                if (IsBigEndian)
                {
                    Array.Reverse(bytes);
                }
                dataList.Add(bytes);
            }

            return WriteMultipleRegister_0x10(SlaveAddress, StartAddress, dataList, id);
        }

        #endregion

        #region 异常处理程序

        /// <summary>
        /// 获取或设置工业通信协议异常
        /// </summary>
        public Action<string, Exception> ModbusException { get; set; }

        #endregion
    }
}
