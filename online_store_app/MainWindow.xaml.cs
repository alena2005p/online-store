using System;
using System.Collections.Generic; 
using System.Windows;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace OnlineStore
{
    public partial class MainWindow : Window
    {
        // Глобальный список для хранения товаров в корзине
        public static List<string> CartItems = new List<string>();

        string connStr = "User Id=SYSTEM;Password=wrt56llm;Data Source=localhost:1521/xepdb1";

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT Product_ID, Product_Name FROM Products_3NF";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ProductsGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбран ли товар в таблице
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите товар из списка!");
                return;
            }

            // Получаем выбранную строку и берем из нее название товара (2-я колонка)
            DataRowView row = (DataRowView)ProductsGrid.SelectedItem;
            string productName = row["Product_Name"].ToString();

            // Добавляем в наш глобальный список
            CartItems.Add(productName);
            MessageBox.Show($"Товар '{productName}' добавлен в корзину!");
        }

        private void BtnOpenCart_Click(object sender, RoutedEventArgs e)
        {
            CartWindow cart = new CartWindow();
            cart.ShowDialog(); // ShowDialog блокирует главное окно, пока открыта корзина
        }

        private void BtnManager_Click(object sender, RoutedEventArgs e)
        {
            // Вместо открытия менеджера, открываем окно авторизации
            LoginWindow loginWin = new LoginWindow();
            loginWin.ShowDialog();
        }
    }
}