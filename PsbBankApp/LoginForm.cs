using System;
using System.Windows.Forms;
using PsbBankApp.Data;

namespace PsbBankApp
{
    public partial class LoginForm : Form
    {
        DbHelper db = new DbHelper();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверка в БД PsbBankDB (таблицы Users и Roles)
            if (db.Login(txtLogin.Text.Trim(), txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
            }
        }

        private void btnExit_Click(object sender, EventArgs e) => Close();
    }
}
