using LoginSystem.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginSystem.UI
{
    public partial class LoginForm : Form
    {
        private readonly UserService _userService;

        public LoginForm()
        {
            InitializeComponent();
            _userService = new UserService();

            // 设置初始状态消息
            //lblStatusMessage.Text = "";
            //lblStatusMessage.ForeColor = Color.Black; // 默认黑色

            // 加载登录图片 (可选)
            // 如果你想从资源文件加载，比如在项目属性 -> Resources 中添加了一张名为 "LockIcon" 的图片
            // picLogo.Image = Properties.Resources.LockIcon;

            // 或者，如果图片在项目根目录下，可以这样加载
            // picLogo.Image = Image.FromFile("lock.png"); // 确保图片路径正确
            // 为了演示，我们先设置一个灰色背景和边框
            picLogo.BackColor = Color.LightGray;
            picLogo.BorderStyle = BorderStyle.FixedSingle;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string employeeId = txtEmployeeId.Text.Trim();
            string password = txtPassword.Text; // 获取密码输入框的文本

            bool success = _userService.TryLogin(employeeId, password, out string message);

            if (success)
            {
                // 登录成功
                //lblStatusMessage.Text = message;
                //lblStatusMessage.ForeColor = Color.Green;
                //MessageBox.Show(message, "登录成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 这里可以打开主窗体，例如：
                MainForm mainForm = new MainForm();

                this.Hide();
                
                mainForm.Show();

                //this.Close(); // 关闭登录窗体

            }
            else
            {
                // 登录失败
                //lblStatusMessage.Text = message;
                //lblStatusMessage.ForeColor = Color.Red;
                MessageBox.Show(message, "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear(); // 清空密码框，方便用户重试
                txtPassword.Focus(); // 光标回到密码框
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close(); // 关闭应用程序
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            // 按回车键时触发登录
            if (e.KeyCode == Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void txtEmployeeId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmployeeId_KeyDown(object sender, KeyEventArgs e)
        {
            // 只有在按下 Enter 键时才进行处理
            if (e.KeyCode == Keys.Enter)
            {
                // 检查当前输入框是否为空
                if (string.IsNullOrWhiteSpace(txtEmployeeId.Text))
                {
                    // 如果为空，弹出提示信息，并阻止焦点跳转
                    MessageBox.Show("工号不能为空。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // 将焦点保持在工号输入框
                    txtEmployeeId.Focus();
                }
                else
                {
                    // 如果不为空，才跳转焦点到密码框
                    e.Handled = true; // 阻止默认行为
                    txtPassword.Focus();
                }
            }
            // 如果按下的不是 Enter 键，此事件不做任何处理
        }

    }
}
