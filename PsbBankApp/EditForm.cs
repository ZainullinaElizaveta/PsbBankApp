using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using PsbBankApp.Data;
using PsbBankApp.Models;

namespace PsbBankApp
{
    public partial class EditForm : Form
    {
        DbHelper db = new DbHelper();
        MortgageApplication currentApp;

        public EditForm(MortgageApplication app = null)
        {
            InitializeComponent();
            currentApp = app;

            if (currentApp != null)
            {
                txtFio.Text = currentApp.ClientFullName;
                txtAmount.Text = currentApp.LoanAmount.ToString("0.##");
                txtTerm.Text = currentApp.TermMonths.ToString();
                txtRate.Text = currentApp.InterestRate.ToString("0.##");
                cmbStatus.SelectedItem = currentApp.Status;
            }
            else
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFio.Text) ||
                !decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0 ||
                !int.TryParse(txtTerm.Text, out int term) || term <= 0 ||
                !decimal.TryParse(txtRate.Text, out decimal rate) || rate <= 0)
            {
                MessageBox.Show("Проверьте правильность заполнения полей!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentApp == null)
            {
                db.ExecuteSql(
                    "INSERT INTO MortgageApplications (ClientFullName, LoanAmount, TermMonths, InterestRate, Status, CreatedDate) VALUES (@fio, @amt, @term, @rate, @st, GETDATE())",
                    new SqlParameter("@fio", txtFio.Text.Trim()),
                    new SqlParameter("@amt", amount),
                    new SqlParameter("@term", term),
                    new SqlParameter("@rate", rate),
                    new SqlParameter("@st", cmbStatus.Text));
            }
            else
            {
                db.ExecuteSql(
                    "UPDATE MortgageApplications SET ClientFullName=@fio, LoanAmount=@amt, TermMonths=@term, InterestRate=@rate, Status=@st WHERE Id=@id",
                    new SqlParameter("@fio", txtFio.Text.Trim()),
                    new SqlParameter("@amt", amount),
                    new SqlParameter("@term", term),
                    new SqlParameter("@rate", rate),
                    new SqlParameter("@st", cmbStatus.Text),
                    new SqlParameter("@id", currentApp.Id));
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
