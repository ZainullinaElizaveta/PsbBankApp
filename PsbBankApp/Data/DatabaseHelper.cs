using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PsbBankApp.Models;

namespace PsbBankApp.Data
{
    public class DbHelper
    {
        // Подключение к вашей БД PsbBankDB на сервере DESKTOP-EUD3EHE
        private string connStr = @"Data Source=DESKTOP-EUD3EHE;Initial Catalog=PsbBankDB;Integrated Security=True;TrustServerCertificate=True";

        // 1. Вход пользователя (проверка логина и пароля)
        public bool Login(string login, string password)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT u.FullName, r.Name 
                               FROM Users u JOIN Roles r ON u.RoleId = r.Id 
                               WHERE u.Login = @login AND u.Password = @pass";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@login", login);
                da.SelectCommand.Parameters.AddWithValue("@pass", password);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    UserSession.FullName = dt.Rows[0][0].ToString();
                    UserSession.RoleName = dt.Rows[0][1].ToString();
                    return true;
                }
                return false;
            }
        }

        //это загрузка всех заявок из БД в коллекцию List
        public List<MortgageApplication> GetApplications()
        {
            var list = new List<MortgageApplication>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MortgageApplications", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new MortgageApplication
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        ClientFullName = row["ClientFullName"].ToString(),
                        LoanAmount = Convert.ToDecimal(row["LoanAmount"]),
                        TermMonths = Convert.ToInt32(row["TermMonths"]),
                        InterestRate = Convert.ToDecimal(row["InterestRate"]),
                        Status = row["Status"].ToString(),
                        CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                    });
                }
            }
            return list;
        }

        //тут добавление, изменение или удаление
        public void ExecuteSql(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
