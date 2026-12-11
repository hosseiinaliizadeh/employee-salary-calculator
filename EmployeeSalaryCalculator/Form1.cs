using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1404_07_10
{
    public partial class frmLogin : Form
    {
        string username = "ha";
        string password = "123";
        int tryToLoginLimimt = 3;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true; // مخفی کردن رمز در تکست باکس به صورت دیفالت
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // بررسی اینکه اگر چک باکس انتخاب نشده بود رمز رو نمایش نده و در غیر این صورت نمایش بده
            if (!checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tryToLoginLimimt != 0)
            {
                tryToLoginLimimt--;
                if (textBox1.Text == "" || textBox2.Text == "")
                {
                    MessageBox.Show("همه موارد را پر کنید");
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox1.Focus();
                }
                else if (textBox1.Text != username || textBox2.Text != password)
                {
                    MessageBox.Show("نام کاربری یا رمز عبور اشتباه است");
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox1.Focus();
                }
                else
                {
                    Form frmMain = new frmMain();
                    this.Hide();
                    frmMain.ShowDialog();
                    this.Show();
                    textBox1.Text = "";
                    textBox2.Text = "";
                    textBox1.Focus();
                }
            }
            else
            {
                MessageBox.Show("شما بیش از حد مجاز برای ورود تلاش ناموفق داشتید");
                Application.Exit();
            }
        }

    }
}
