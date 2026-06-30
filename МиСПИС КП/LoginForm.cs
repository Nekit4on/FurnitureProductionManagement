using System;
using System.Windows.Forms;
using МиСПИС_КП;

namespace FurnitureApp
{
    public class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private CheckBox chkShowPassword;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация";
            this.Size = new System.Drawing.Size(300, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblLogin = new Label { Text = "Логин:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            txtLogin = new TextBox { Location = new System.Drawing.Point(120, 17), Width = 140 };

            Label lblPass = new Label { Text = "Пароль:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            txtPassword = new TextBox { Location = new System.Drawing.Point(120, 57), Width = 140, PasswordChar = '*' };

            chkShowPassword = new CheckBox { Text = "Показать пароль", Location = new System.Drawing.Point(120, 90), AutoSize = true };
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';

            btnLogin = new Button { Text = "Войти", Location = new System.Drawing.Point(100, 125), Width = 90 };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.AddRange(new Control[] { lblLogin, txtLogin, lblPass, txtPassword, chkShowPassword, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            DataService ds = new DataService();
            if (ds.CheckLogin(login, pass))
            {
                this.Hide();
                new MainForm().ShowDialog();
                this.Close();
            }
            else
                MessageBox.Show("Неверный логин или пароль.");
        }
    }
}