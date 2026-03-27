using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoginSystem.DAL;

namespace LoginSystem.BLL
{
    public class UserService
    {
        private readonly EmployeeDataAccess _dataAccess;

        public UserService()
        {
            _dataAccess = new EmployeeDataAccess();
        }

        /// <summary>
        /// 尝试用户登录
        /// </summary>
        /// <param name="employeeId">工号</param>
        /// <param name="password">密码</param>
        /// <param name="message">返回的提示信息</param>
        /// <returns>登录是否成功</returns>
        public bool TryLogin(string employeeId, string password, out string message)
        {
            message = "";

            // 1. 简单的输入校验
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                message = "请输入工号。";
                return false;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                message = "请输入密码。";
                return false;
            }

            // 2. 调用数据访问层进行验证
            int result = _dataAccess.ValidateCredentials(employeeId, password);

            switch (result)
            {
                case 0:
                    message = "登录成功！";
                    return true;
                case 1:
                    message = "登录失败：工号不存在。";
                    return false;
                case 2:
                    message = "登录失败：密码错误。";
                    return false;
                case -1:
                default:
                    message = "登录失败：系统错误，请稍后再试。";
                    return false;
            }
        }
    }
}