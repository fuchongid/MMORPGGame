using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReadExcel
{
    public partial class FormTest : Form
    {
        public FormTest()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        //关闭
        private void btnExit_Click(object sender, EventArgs e)
        {
            //关闭窗口
            //this.Close();
            //退出应用程序
            //Application.Exit();
            //退出应用程序
            Environment.Exit(-1);
        }

        //登录事件
        private void btnLogin_Click(object sender, EventArgs e)
        {
            FrmMain frm = new FrmMain();
            frm.Show();

            this.Hide();
        }

        private void FormTest_Load(object sender, EventArgs e)
        {

        }
    }
}
