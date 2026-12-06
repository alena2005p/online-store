using System;
using System.Windows;
using Oracle.ManagedDataAccess.Client;

namespace OnlineStore
{
    public partial class LoginWindow : Window
    {
      
        string connStr = "User Id=SYSTEM;Password=wrt56llm;Data Source=localhost:1521/xepdb1";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Заполните все поля!");
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    // Ищем работника по имени и телефону
                    string query = "SELECT User_ID FROM Users_3NF WHERE Login = :login AND Password = :pass";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(new OracleParameter("login", login));
                    cmd.Parameters.Add(new OracleParameter("pass", password));

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        // Вход успешен — открываем окно Менеджера
                        ManagerWindow manager = new ManagerWindow();
                        manager.Show();
                        this.Close(); // Закрываем окно входа
                    }
                    else
                    {
                        ShowError("Доступ запрещен. Неверный логин или пароль.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
