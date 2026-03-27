using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;


namespace LoginSystem.Common
{
    public static class SecurityHelper
    {
        /// <summary>
        /// 使用 SHA256 对密码进行哈希加密
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <returns>加密后的哈希值（小写十六进制字符串）</returns>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // 将密码字符串转换为字节数组
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                // 计算哈希值
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // 将字节数组转换为十六进制字符串
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}