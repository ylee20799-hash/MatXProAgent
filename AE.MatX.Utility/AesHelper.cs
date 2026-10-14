using System.Text;
using System.Security.Cryptography;

namespace AE.MatX.Utility
{
    /*****************************************************************************
    ///类名称:    AesHelper
    ///功能描述:  提供高级加密标准算法辅助工具的辅助操作
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 提供高级加密标准算法辅助工具的辅助操作
    /// </summary>
    public static class AesHelper
    {
        // 默认参数
        /// <summary>
        /// 保存密钥长度
        /// </summary>
        private const int KeySize = 256;
        /// <summary>
        /// 保存加密分组长度
        /// </summary>
        private const int BlockSize = 128;
        /// <summary>
        /// 保存密钥派生的迭代次数
        /// </summary>
        private const int Iterations = 10000;

        /// <summary>
        /// 生成随机密钥和IV
        /// </summary>
        public static (byte[] Key, byte[] IV) GenerateKeyAndIV()
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.GenerateKey();
                aes.GenerateIV();
                return (aes.Key, aes.IV);
            }
        }

        /// <summary>
        /// 从密码生成密钥
        /// </summary>
        public static byte[] GenerateKeyFromPassword(string password, byte[] salt = null)
        {
            salt ??= GenerateRandomSalt();
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return deriveBytes.GetBytes(32); // 256 bits
            }
        }

        /// <summary>
        /// 生成随机盐值
        /// </summary>
        public static byte[] GenerateRandomSalt(int size = 16)
        {
            byte[] salt = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        /// <summary>
        /// AES加密字节数组
        /// </summary>
        public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv,
                                   CipherMode mode = CipherMode.CBC,
                                   PaddingMode padding = PaddingMode.PKCS7)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("数据不能为空");
            if (key == null || key.Length != 32)
                throw new ArgumentException("密钥必须是32字节(256位)");
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV必须是16字节(128位)");

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = mode;
                aes.Padding = padding;

                using (MemoryStream memoryStream = new MemoryStream())
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                {
                    cryptoStream.Write(data, 0, data.Length);
                    cryptoStream.FlushFinalBlock();
                    return memoryStream.ToArray();
                }
            }
        }

        /// <summary>
        /// AES解密字节数组
        /// </summary>
        public static byte[] Decrypt(byte[] encryptedData, byte[] key, byte[] iv,
                                   CipherMode mode = CipherMode.CBC,
                                   PaddingMode padding = PaddingMode.PKCS7)
        {
            if (encryptedData == null || encryptedData.Length == 0)
                throw new ArgumentException("加密数据不能为空");
            if (key == null || key.Length != 32)
                throw new ArgumentException("密钥必须是32字节(256位)");
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV必须是16字节(128位)");

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = mode;
                aes.Padding = padding;

                using (MemoryStream memoryStream = new MemoryStream(encryptedData))
                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                using (MemoryStream resultStream = new MemoryStream())
                {
                    cryptoStream.CopyTo(resultStream);
                    return resultStream.ToArray();
                }
            }
        }
        /// <summary>
        /// 加密字符串
        /// </summary>
        public static string EncryptString(this string plainText, byte[] key, byte[] iv,
                                         CipherMode mode = CipherMode.CBC,
                                         PaddingMode padding = PaddingMode.PKCS7,
                                         Encoding encoding = null)
        {
            if (string.IsNullOrEmpty(plainText))
                return string.Empty;

            encoding ??= Encoding.UTF8;
            byte[] data = encoding.GetBytes(plainText);
            byte[] encrypted = Encrypt(data, key, iv, mode, padding);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 解密字符串
        /// </summary>
        public static string DecryptString(this string encryptedText, byte[] key, byte[] iv,
                                         CipherMode mode = CipherMode.CBC,
                                         PaddingMode padding = PaddingMode.PKCS7,
                                         Encoding encoding = null)
        {
            if (string.IsNullOrEmpty(encryptedText))
                return string.Empty;

            encoding ??= Encoding.UTF8;
            byte[] encryptedData = Convert.FromBase64String(encryptedText);
            byte[] decrypted = Decrypt(encryptedData, key, iv, mode, padding);
            return encoding.GetString(decrypted);
        }

        /// <summary>
        /// 使用密码加密字符串（自动生成盐和IV）
        /// </summary>
        public static string EncryptWithPassword(this string plainText, string password,
                                               out byte[] salt, out byte[] iv,
                                               Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;
            salt = GenerateRandomSalt();
            iv = GenerateRandomSalt(16); // IV也是16字节

            byte[] key = GenerateKeyFromPassword(password, salt);
            byte[] data = encoding.GetBytes(plainText);
            byte[] encrypted = Encrypt(data, key, iv);

            return Convert.ToBase64String(encrypted);
        }
        /// <summary>
        /// 使用密码加密字符串（自动生成盐和IV）
        /// </summary>
        public static string EncryptWithPassword(this string plainText, string password,
                                               Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;

            string slatHex = "31 CB C8 57 9F 35 C7 1D A6 BA F8 DC 98 B1 70 43";
            string ivHex = "7D 94 50 C8 83 0D 29 72 FC B1 E0 EC 76 D2 1A 39";
            var salt = ByteHelper.HexStrToByte(slatHex);
            var iv = ByteHelper.HexStrToByte(ivHex); // IV也是16字节

            byte[] key = GenerateKeyFromPassword(password, salt);
            byte[] data = encoding.GetBytes(plainText);
            byte[] encrypted = Encrypt(data, key, iv);

            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 使用密码解密字符串
        /// </summary>
        public static string DecryptWithPassword(this string encryptedText, string password,
                                               byte[] salt, byte[] iv,
                                               Encoding encoding = null)
        {
            encoding ??= Encoding.UTF8;
            byte[] key = GenerateKeyFromPassword(password, salt);
            byte[] encryptedData = Convert.FromBase64String(encryptedText);
            byte[] decrypted = Decrypt(encryptedData, key, iv);

            return encoding.GetString(decrypted);
        }

        /// <summary>
        /// 使用密码解密字符串
        /// </summary>
        public static string DecryptWithPassword(this string encryptedText, string password,
                                               Encoding encoding = null)
        {
            string slatHex = "31 CB C8 57 9F 35 C7 1D A6 BA F8 DC 98 B1 70 43";
            string ivHex = "7D 94 50 C8 83 0D 29 72 FC B1 E0 EC 76 D2 1A 39";
            var salt = ByteHelper.HexStrToByte(slatHex);
            var iv = ByteHelper.HexStrToByte(ivHex); // IV也是16字节
            encoding ??= Encoding.UTF8;
            byte[] key = GenerateKeyFromPassword(password, salt);
            byte[] encryptedData = Convert.FromBase64String(encryptedText);
            byte[] decrypted = Decrypt(encryptedData, key, iv);

            return encoding.GetString(decrypted);
        }
    }

}
