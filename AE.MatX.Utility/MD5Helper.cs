using System.Text;
using System.Security.Cryptography;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    MD5Helper
    ///功能描述:  提供消息摘要计算辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供消息摘要计算辅助工具的辅助操作
    /// </summary>
    public static class MD5Helper
    {
        /// <summary>
        /// 生成32位小写MD5哈希
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>32位小写MD5哈希值</returns>
        public static string MD5_32(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 将字节数组转换为16进制字符串
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // x2表示小写16进制格式
                }

                return sb.ToString();
            }
        }

        /// <summary>
        /// 生成16位小写MD5哈希(实际上是32位MD5的中间16位)
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>16位小写MD5哈希值</returns>
        public static string MD5_16(string input)
        {
            string md5_32 = MD5_32(input);
            return md5_32.Substring(8, 16); // 从32位MD5中截取中间16位
        }

        /// <summary>
        /// 生成64位小写MD5哈希(实际上是两次32位MD5的组合)
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>64位小写MD5哈希值</returns>
        public static string MD5_64(string input)
        {
            string firstHash = MD5_32(input);
            string secondHash = MD5_32(firstHash + input); // 加盐增强安全性
            return firstHash + secondHash;
        }

        /// <summary>
        /// 生成文件的32位小写MD5哈希
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>32位小写MD5哈希值</returns>
        public static string MD5File_32(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return string.Empty;
            }

            using (var md5 = MD5.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hashBytes = md5.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        /// <summary>
        /// 生成文件的64位小写MD5哈希
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <returns>64位小写MD5哈希值</returns>
        public static string MD5File_64(string filePath)
        {
            string firstHash = MD5File_32(filePath);
            if (string.IsNullOrEmpty(firstHash))
            {
                return string.Empty;
            }

            using (var md5 = MD5.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hashBytes = md5.ComputeHash(stream);
                string secondHash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                return firstHash + secondHash;
            }
        }
    }
}
