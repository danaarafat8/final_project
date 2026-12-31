using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyCoverter
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            ConfigureScreen();

            btnLogin.Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();

        }
        private void Login()
        {
            string username = txtUsername.Text.ToString();
            string password = txtPassword.Text.ToString();

            if (username == "" || password == "")
            {
                MessageBox.Show(
                   "الرجاء اخال اسم المستخدم وكلمة المرور",
                   "تنبيه",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
               );
                return;
            }
           

           else if (username == "Admin" && password == "123")
            {
                MessageBox.Show(
                    "تم تسجيل الدخول بنجاح",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                MainForm main = new MainForm();

                this.Hide();

                main.Show();


            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtUsername.Focus();
            }
            txtUsername.Text = username;

        }
       
        public  void ConfigureScreen()
        {
            this.Text = "تسجيل الدخول";
            this.StartPosition = FormStartPosition.CenterScreen;

            txtPassword.UseSystemPasswordChar = true;
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                Login();
                e.SuppressKeyPress = true;
            }
        }
    }
    
    
}

