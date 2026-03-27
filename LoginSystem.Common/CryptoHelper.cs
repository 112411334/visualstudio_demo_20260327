using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Security.Cryptography;

namespace LoginSystem.Common
{
    /// <summary>
    /// 提供加密和解密的辅助方法
    /// </summary>
    public static class CryptoHelper
    {
        // 注意：在生产环境中，密钥和向量不应硬编码在源代码中。
        // 它们应该存储在安全的位置，例如受保护的注册表项、加密的配置文件或硬件安全模块 (HSM)。
        // 以下密钥仅为示例，您在使用时必须更换为自己的随机生成的密钥。
        private static readonly byte[] Key = { 0x41, 0x72, 0x65, 0x79, 0x6F, 0x75, 0x4D, 0x79, 0x53, 0x65, 0x63, 0x72, 0x65, 0x74, 0x4B, 0x65, 0x79, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x30, 0x31, 0x32, 0x33, 0x34, 0x35 }; // 32 bytes for AES-256
        private static readonly byte[] IV = { 0x54, 0x68, 0x69, 0x73, 0x49, 0x73, 0x4D, 0x79, 0x56, 0x65, 0x63, 0x74, 0x6F, 0x72, 0x49, 0x6E}; // 16 bytes for AES

        /// <summary>
        /// 加密字符串
        /// </summary>
        /// <param name="plainText">待加密的明文</param>
        /// <returns>加密后的 Base64 字符串</returns>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            byte[] encrypted;
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                    }
                    encrypted = msEncrypt.ToArray();
                }
            }
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 解密字符串
        /// </summary>
        /// <param name="cipherText">待解密的 Base64 字符串</param>
        /// <returns>解密后的明文</returns>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            string plaintext = null;
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msDecrypt = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return plaintext;
        }
    }
}