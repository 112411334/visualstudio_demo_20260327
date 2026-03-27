using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using LoginSystem.Common;
using System.Configuration;



namespace LoginSystem.DAL
{
    public class EmployeeDataAccess
    {
        // TODO: 请修改为您的 SQL Server 2008 实际连接字符串
        //private readonly string _connectionString = "Data Source=localhost;Initial Catalog=bhair;Integrated Security=True;";
        private readonly string _connectionString;

        public EmployeeDataAccess()
        {
            // 1. 从配置文件读取原始连接字符串
            string rawConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // 2. 解析并替换加密的密码
            _connectionString = ReplaceEncryptedPassword(rawConnectionString);
        }


        /// <summary>
        /// 解析连接字符串，找到加密的密码，解密后，返回新的连接字符串
        /// </summary>
        private string ReplaceEncryptedPassword(string rawConnectionString)
        {
            // 使用分号分割连接字符串的各个部分
            var parts = rawConnectionString.Split(';').Select(p => p.Trim()).ToArray();

            for (int i = 0; i < parts.Length; i++)
            {
                var part = parts[i];
                if (part.StartsWith("Password=", StringComparison.OrdinalIgnoreCase))
                {
                    // 找到 Password 部分
                    int equalsIndex = part.IndexOf('=');
                    string encryptedPassword = part.Substring(equalsIndex + 1);

                    // 解密密码
                    string decryptedPassword = CryptoHelper.Decrypt(encryptedPassword);

                    // 用解密后的密码替换掉原来的加密密码
                    parts[i] = $"Password={decryptedPassword}";
                    break; // 找到并替换后退出循环
                }
            }

            // 3. 将各部分重新组合成新的连接字符串
            return string.Join(";", parts);
        }






        /// <summary>
        /// 验证用户凭据
        /// </summary>
        /// <param name="employeeId">员工工号</param>
        /// <param name="password">用户输入的密码（未加密）</param>
        /// <returns>0-成功, 1-用户不存在, 2-密码错误, -1-系统错误</returns>
        public int ValidateCredentials(string employeeId, string password)
        {
            string hashedPassword = SecurityHelper.HashPassword(password);
            string query = "SELECT PasswordHash FROM Employees WHERE EmployeeID = @EmpId";

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EmpId", employeeId);
                        var result = command.ExecuteScalar();

                        if (result == null)
                        {
                            // 用户不存在
                            return 1;
                        }

                        string storedHash = result.ToString();
                        if (storedHash.Equals(hashedPassword, StringComparison.OrdinalIgnoreCase))
                        {
                            // 验证成功
                            return 0;
                        }
                        else
                        {
                            // 密码错误
                            return 2;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // 发生数据库异常
                return -1;
            }
        }
    }
}