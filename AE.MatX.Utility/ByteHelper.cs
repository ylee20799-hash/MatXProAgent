using System.Text;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Runtime.Serialization.Formatters.Binary;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    ByteHelper
    ///功能描述:  提供字节数据转换辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供字节数据转换辅助工具的辅助操作
    /// </summary>
    public static class ByteHelper
    {
        /// <summary>
        /// 字节转float
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static float ByteArrayToFloat(byte[] bytes, bool isLittleEndian = true)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));
            if (bytes.Length != 4)
                throw new ArgumentException("byte数组长度必须为4", nameof(bytes));

            // 如果是小端序且系统也是小端序，直接转换
            if (isLittleEndian == BitConverter.IsLittleEndian)
            {
                return BitConverter.ToSingle(bytes, 0);
            }
            else
            {
                // 反转字节数组以适配不同字节序
                byte[] swappedBytes = (byte[])bytes.Clone();
                Array.Reverse(swappedBytes);
                return BitConverter.ToSingle(swappedBytes, 0);
            }
        }

        /// <summary>
        /// 16进制字符串转float
        /// </summary>
        /// <param name="hexString"></param>
        /// <param name="isLittleEndian"></param>
        /// <returns></returns>
        public static float HexStrToFloat(string hexString, bool isLittleEndian = true)
        {
            byte[] hexStrTobyte = HexStrToByte(hexString);
            return ByteArrayToFloat(hexStrTobyte, isLittleEndian);
        }

        /// <summary>
        /// 十六进制字符串转byte[]
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] HexStrToByte(string hexString)
        {
            hexString = hexString.Trim().Replace(" ", "");
            if ((hexString.Length % 2) != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2).Trim(), 16);
            return returnBytes;
        }

        /// <summary>
        /// 字节数组转16进制字符串
        /// </summary>
        /// <param name=”bytes”></param>
        /// <returns></returns>
        public static string ToHexStr(this byte[] bytes, bool isSpace = true)
        {
            var returnStr = ByteToHexStr(bytes, isSpace);
            return returnStr;
        }

        /// <summary>
        /// 将 int 转换为 byte[]
        /// </summary>
        /// <param name="value">要转换的整数</param>
        /// <param name="isLittleEndian">是否使用小端序</param>
        /// <returns>4字节的 byte[]</returns>
        public static byte[] ToByte(this int value, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(value);

            if (BitConverter.IsLittleEndian != isLittleEndian)
            {
                Array.Reverse(bytes);
            }

            return bytes;
        }

        /// <summary>
        /// string类型转换成byte[]数组
        /// </summary>
        /// <param name="sourceString"></param>
        /// <returns></returns>
        public static byte[] ToByte(this string sourceString)
        {
            int i = 0, n = 0;
            int j = (sourceString.Length) / 2;

            byte[] a = new byte[j];
            for (i = 0, n = 0; n < j; i += 2, n++)
            {
                a[n] = Convert.ToByte(sourceString.Substring(i, 2), 16);
            }
            return a;
        }

        /// <summary>
        /// 将 float 转换为十六进制字符串，并支持指定字节序
        /// </summary>
        /// <param name="f1">要转换的浮点数</param>
        /// <param name="isLittleEndian">是否使用小端序，默认与系统一致</param>
        /// <returns>格式如 "01 23 45 67" 的十六进制字符串</returns>
        public static byte[] ToByte(this float f1, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(f1);

            // 如果字节序不匹配，反转字节数组
            if (BitConverter.IsLittleEndian != isLittleEndian)
            {
                Array.Reverse(bytes);
            }
            return bytes;
        }

        /// <summary>
        /// 将 float 转换为十六进制字符串，并支持指定字节序
        /// </summary>
        /// <param name="f1">要转换的浮点数</param>
        /// <param name="isLittleEndian">是否使用小端序，默认与系统一致</param>
        /// <returns>格式如 "01 23 45 67" 的十六进制字符串</returns>
        public static byte[] ToByte(this short f1, bool isLittleEndian = true)
        {
            byte[] bytes = BitConverter.GetBytes(f1);

            // 如果字节序不匹配，反转字节数组
            if (BitConverter.IsLittleEndian != isLittleEndian)
            {
                Array.Reverse(bytes);
            }
            return bytes;
        }

        /// <summary>
        /// 字符串转Unicode
        /// </summary>
        /// <param name="source">源字符串</param>
        /// <returns>Unicode编码后的字符串</returns>
        public static string String2Unicode(string source)
        {
            var bytes = Encoding.Unicode.GetBytes(source);
            var stringBuilder = new StringBuilder();
            for (var i = 0; i < bytes.Length; i += 2)
            {
                stringBuilder.AppendFormat("\\u{0}{1}", bytes[i + 1].ToString("x").PadLeft(2, '0'), bytes[i].ToString("x").PadLeft(2, '0'));
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Unicode转字符串
        /// </summary>
        /// <param name="source">经过Unicode编码的字符串</param>
        /// <returns>正常字符串</returns>
        public static string Unicode2String(string source)
        {
            return new Regex(@"\\u([0-9A-F]{4})", RegexOptions.IgnoreCase | RegexOptions.Compiled).Replace(source, x => Convert.ToChar(Convert.ToUInt16(x.Result("$1"), 16)).ToString());
        }

        /// <summary>
        /// byte[]转十六进制字符串
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="isSpace">是否有空格</param>
        /// <returns></returns>
        public static string ByteToHexStr(byte[] buffer, bool isSpace = true)
        {
            StringBuilder strBuider = new StringBuilder();
            for (int index = 0; index < buffer.Length; index++)
            {
                if (isSpace)
                {
                    strBuider.Append(((int)buffer[index]).ToString("X2") + " ");
                }
                else
                {
                    strBuider.Append(((int)buffer[index]).ToString("X2"));
                }
            }

            string str = strBuider.ToString();
            if (isSpace)
                str = str.Substring(0, str.Length - 1);
            return str;
        }

        /// <summary>
        /// 字节目标字符编码字符串
        /// </summary>
        /// <param name="bytes">字节</param>
        public static string BytesToAsciiString(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            return Encoding.ASCII.GetString(bytes);
        }

        /// <summary>
        /// 字节目标字符串
        /// </summary>
        /// <param name="bytes">字节</param>
        public static string BytesToString(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            return Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// 字节目标统一字符编码字符串
        /// </summary>
        /// <param name="bytes">字节</param>
        public static string BytesToUnicodeString(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            return Encoding.Unicode.GetString(bytes);
        }

        /// <summary>
        /// 字节目标默认值字符串
        /// </summary>
        /// <param name="bytes">字节</param>
        public static string BytesToDefaultString(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            return Encoding.Default.GetString(bytes);
        }

        /// <summary>
        /// float格式转换成八位的十六进制
        /// </summary>
        /// <param name="f1"></param>
        /// <returns></returns>
        public static string FloatToHex(float f1)//
        {
            string str = "";
            byte[] b1 = BitConverter.GetBytes(f1);
            foreach (int tmp in b1)
            {
                str += Convert.ToString(tmp, 16);
                str += " ";
            }
            return str;
        }

        /// <summary>
        /// 8位16进制数转成float格式
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static float HexToFloat(string hex)
        {
            float f1;
            byte[] b2 = new byte[4];
            string str = "";

            string tmp_b2 = Convert.ToString(hex.Trim());

            tmp_b2 = tmp_b2.Replace(" ", "");//删除字符串中间的空格

            if (tmp_b2.Length != 8)
            {
                //判断输入字符串的长度是否合适
                throw new Exception("十六进制转换浮点失败，格式错误。");
            }
            //将收到的字符串分成4个字节，这4个字节是字符串的形式
            string tmp_char1 = tmp_b2.Substring(0, 2);
            string tmp_char2 = tmp_b2.Substring(2, 2);
            string tmp_char3 = tmp_b2.Substring(4, 2);
            string tmp_char4 = tmp_b2.Substring(6, 2);
            //将4字节的字符串格式转换成16进制的byte格式
            b2[3] = Convert.ToByte(tmp_char1, 16);
            b2[2] = Convert.ToByte(tmp_char2, 16);
            b2[1] = Convert.ToByte(tmp_char3, 16);
            b2[0] = Convert.ToByte(tmp_char4, 16);

            //将16进制byte转换成浮点数格式
            f1 = BitConverter.ToSingle(b2, 0);
            return f1;
        }

        /// <summary>
        /// 把字符串转换为Hex
        /// </summary>
        /// <param name="s">从字符串转换到16进制表示的字符串</param>
        /// <param name="charset">编码,如"utf-8","gb2312"</param>
        /// <param name="fenge">是否每字符用逗号分隔</param>
        /// <returns></returns>
        public static string ToHex(string s, string charset, bool fenge, string index = " ")
        {
            if ((s.Length % 2) != 0)
            {
                s += " ";//空格
                         //throw new ArgumentException("s is not valid chinese string!");
            }
            if (s.Substring(s.Length - 1) == " ")
                s = s.Substring(0, s.Length - 1);
            System.Text.Encoding chs = System.Text.Encoding.GetEncoding(charset);
            byte[] bytes = chs.GetBytes(s);
            string str = "";
            for (int i = 0; i < bytes.Length; i++)
            {
                str += string.Format("{0:X}", bytes[i]);
                if (fenge && (i != bytes.Length - 1))
                {
                    str += string.Format("{0}", index);
                }
            }
            return str.ToLower();
        }

        /// <summary>
        /// 把Hex转换为字符串
        /// </summary>
        /// <param name="hex">从16进制转换成utf编码的字符串</param>
        /// <param name="charset">编码,如"utf-8","gb2312"</param>
        /// <returns></returns>
        public static string UnHex(string hex, string charset)
        {
            if (hex == null)
                throw new ArgumentNullException("hex");
            hex = hex.Replace(",", "");
            hex = hex.Replace("\n", "");
            hex = hex.Replace("\\", "");
            hex = hex.Replace(" ", "");
            if (hex.Length % 2 != 0)
            {
                hex += "20";//空格
                throw new ArgumentException("hex is not a valid number!", "hex");
            }
            // 需要将 hex 转换成 byte 数组
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                try
                {
                    // 每两个字符是一个 byte
                    bytes[i] = byte.Parse(hex.Substring(i * 2, 2),
                    System.Globalization.NumberStyles.HexNumber);
                }
                catch
                {
                    // Rethrow an exception with custom message.
                    throw new ArgumentException("hex is not a valid hex number!", "hex");
                }
            }
            Encoding chs = Encoding.GetEncoding(charset);
            return chs.GetString(bytes);
        }

        /// <summary>
        /// Int转byte
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static byte[] IntToBitConverter(int num)
        {
            byte[] bytes = BitConverter.GetBytes(num);
            return bytes;
        }

        /// <summary>
        /// 十六进制目标整数32
        /// </summary>
        /// <param name="hexStr">十六进制字符串</param>
        /// <param name="isLittleEndian">是否小端字节序</param>
        public static int HexToInt32(string hexStr, bool isLittleEndian = true)
        {
            byte[] hexStrToByte = HexStrToByte(hexStr);
            return BitToInt32(hexStrToByte, isLittleEndian);
        }

        /// <summary>
        /// byte转Int
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static int BitToInt32(byte[] bytes, bool isLittleEndian = true)
        {
            // 如果是小端序且系统也是小端序，直接转换
            if (isLittleEndian == BitConverter.IsLittleEndian)
            {
                return BitConverter.ToInt32(bytes, 0);
            }
            else
            {
                // 反转字节数组以适配不同字节序
                byte[] swappedBytes = (byte[])bytes.Clone();
                Array.Reverse(swappedBytes);
                return BitConverter.ToInt32(swappedBytes, 0);
            }
        }

        /// <summary>
        /// 从指定索引开始提取指定长度的子字节数组
        /// </summary>
        /// <param name="data">原始字节数组</param>
        /// <param name="startIndex">起始索引（从0开始）</param>
        /// <param name="length">要提取的字节长度</param>
        /// <returns>新的字节数组</returns>
        public static byte[] SubArray(this byte[] data, int startIndex, int length)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (startIndex < 0 || length < 0)
                throw new ArgumentOutOfRangeException("起始索引和长度必须大于等于0");
            if (startIndex + length > data.Length)
                throw new ArgumentException("提取范围超出原始数组长度");

            byte[] result = new byte[length];
            Array.Copy(data, startIndex, result, 0, length);
            return result;
        }

        /// <summary> 
        /// 将一个object对象序列化，返回一个byte[]         
        /// </summary> 
        /// <param name="obj">能序列化的对象</param>         
        /// <returns></returns> 
        [Obsolete("Obsolete")]
        public static byte[] ObjectToBytes(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            using (MemoryStream ms = new MemoryStream())
            {
                IFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, obj);
                return ms.ToArray(); // 返回实际写入的数据
            }
        }

        /// <summary> 
        /// 将一个序列化后的byte[]数组还原         
        /// </summary>
        /// <param name="Bytes"></param>         
        /// <returns></returns> 
        [Obsolete("Obsolete")]
        public static object BytesToObject(byte[] Bytes)
        {
            using (MemoryStream ms = new MemoryStream(Bytes))
            {
                IFormatter formatter = new BinaryFormatter(); return formatter.Deserialize(ms);
            }
        }

        /// <summary>
        /// 字节合并
        /// </summary>
        /// <param name="data1">数据1</param>
        /// <param name="data2">数据2</param>
        public static byte[] ByteMerge(byte[] data1, byte[] data2)
        {
            byte[] data = new byte[data1.Length + data2.Length];
            Array.Copy(data1, data, data1.Length);
            Array.Copy(data2, 0, data, data1.Length, data2.Length);
            return data;
        }

    }
}
