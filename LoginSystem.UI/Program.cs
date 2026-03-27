using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LoginSystem.UI
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        
        [STAThread]
        static void Main()
        {

            // 临时代码，用于生成加密后的密码
            string originalPassword = "XYZxyz123!@#";
            string encryptedPassword = LoginSystem.Common.CryptoHelper.Encrypt(originalPassword);
            Console.WriteLine($"加密后的密码:{encryptedPassword}");

            string decryptedPassword = LoginSystem.Common.CryptoHelper.Decrypt(encryptedPassword);
            Console.WriteLine($"解密后的密码:{decryptedPassword}");




            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
