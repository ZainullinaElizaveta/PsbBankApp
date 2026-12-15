using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using PsbBankApp.Data;
using PsbBankApp.Models;

namespace PsbBankApp
{
    public partial class MainForm : Form
    {
        DbHelper db = new DbHelper();
        List<MortgageApplication> allApps = new List<MortgageApplication>();

        public MainForm()
        {
            InitializeComponent();
            cmbSort.SelectedIndex = 0;
            LoadData();
            UpdateAccess();
        }

        //загрузка данных из БД в коллекцию и таблицу
        public void LoadData()
        {
            allApps = db.GetApplications();
            ShowFilteredData();
        }

        //поиск по ФИО и сортировка коллекции
        private void ShowFilteredData()
        {
            string search = txtSearch.Text.Trim().ToLower();
            var result = allApps.Where(a => a.ClientFullName.ToLower().Contains(search));

            if (cmbSort.SelectedIndex == 1) result = result.OrderBy(a => a.LoanAmount);
            if (cmbSort.SelectedIndex == 2) result = result.OrderByDescending(a => a.LoanAmount);

            dgvApps.DataSource = result.ToList();

            if (dgvApps.Columns.Count > 0)
            {
                dgvApps.Columns["Id"].HeaderText = "№";
                dgvApps.Columns["ClientFullName"].HeaderText = "ФИО клиента";
                dgvApps.Columns["LoanAmount"].HeaderText = "Сумма";
                dgvApps.Columns["TermMonths"].HeaderText = "Срок (мес.)";
                dgvApps.Columns["InterestRate"].HeaderText = "Ставка (%)";
                dgvApps.Columns["Status"].HeaderText = "Статус";
                dgvApps.Columns["CreatedDate"].HeaderText = "Дата";
            }
        }

        // Проверка прав (администратор или сотрудник)
        public void UpdateAccess()
        {
            lblUser.Text = $"Пользователь: {UserSession.FullName} ({UserSession.RoleName})";
            btnAdd.Enabled = UserSession.IsAdmin;
            btnEdit.Enabled = UserSession.IsAdmin;
            btnDelete.Enabled = UserSession.IsAdmin;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ShowFilteredData();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ShowFilteredData();

        // Удаление заявки
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvApps.CurrentRow == null) return;
            var app = (MortgageApplication)dgvApps.CurrentRow.DataBoundItem;

            if (MessageBox.Show($"Удалить заявку клиента {app.ClientFullName}?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                db.ExecuteSql("DELETE FROM MortgageApplications WHERE Id = @id", new SqlParameter("@id", app.Id));
                LoadData();
            }
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            new CalcForm().ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (new LoginForm().ShowDialog() == DialogResult.OK)
            {
                UpdateAccess();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (new EditForm().ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvApps.CurrentRow == null) return;
            var app = (MortgageApplication)dgvApps.CurrentRow.DataBoundItem;

            if (new EditForm(app).ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
