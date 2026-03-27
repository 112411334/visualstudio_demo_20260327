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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            // 当主窗体关闭时，关闭整个应用程序
            // 这行代码确保了当最后一个窗体（即主窗体）被关闭时，应用程序才会结束。
            this.FormClosed += (s, args) => Application.Exit(); // 确保关闭主窗体时退出应用程序
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit(); // 直接退出应用程序
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btn_ok_Click(object sender, EventArgs e)
        {

        }
    }
}
