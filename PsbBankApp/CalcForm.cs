using System;
using System.Data;
using System.Windows.Forms;

namespace PsbBankApp
{
    public partial class CalcForm : Form
    {
        public CalcForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // проверка корректности ввода (защита от пустых полей, букв и отрицательных чисел)
            if (!double.TryParse(txtAmount.Text, out double amount) || amount <= 0 ||
                !int.TryParse(txtTerm.Text, out int months) || months <= 0 ||
                !double.TryParse(txtRate.Text, out double rate) || rate <= 0)
            {
                MessageBox.Show("Введите корректные положительные числа во все поля!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //здесь расчёт аннуитетного платежа
            double monthlyRate = rate / 12.0 / 100.0; // месячная ставка
            double k = Math.Pow(1 + monthlyRate, months);
            double monthlyPayment = amount * (monthlyRate * k) / (k - 1);
            double totalOverpay = (monthlyPayment * months) - amount;

            lblMonthly.Text = $"Ежемесячный платёж: {monthlyPayment:N2} руб.";
            lblOverpay.Text = $"Общая переплата: {totalOverpay:N2} руб.";

            //а тут формирование помесячного графика платежей в таблицу
            DataTable schedule = new DataTable();
            schedule.Columns.Add("Месяц");
            schedule.Columns.Add("Платёж (руб.)");
            schedule.Columns.Add("Основной долг (руб.)");
            schedule.Columns.Add("Проценты (руб.)");
            schedule.Columns.Add("Остаток долга (руб.)");

            double balance = amount;
            for (int m = 1; m <= months; m++)
            {
                double interestPart = balance * monthlyRate;
                double principalPart = monthlyPayment - interestPart;
                balance -= principalPart;
                if (balance < 0) balance = 0;

                schedule.Rows.Add(
                    m,
                    monthlyPayment.ToString("N2"),
                    principalPart.ToString("N2"),
                    interestPart.ToString("N2"),
                    balance.ToString("N2")
                );
            }

            dgvSchedule.DataSource = schedule;
        }
    }
}
