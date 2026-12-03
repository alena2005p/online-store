using System.Windows;

namespace OnlineStore
{
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();
            LoadCartItems(); // Вызываем загрузку при открытии
        }

        private void LoadCartItems()
        {
            CartList.Items.Clear(); // Очищаем на всякий случай

            // Если корзина пуста
            if (MainWindow.CartItems.Count == 0)
            {
                CartList.Items.Add("Ваша корзина пуста");
                return;
            }

            // Если есть товары, добавляем их в список
            foreach (string item in MainWindow.CartItems)
            {
                CartList.Items.Add(item);
            }
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.CartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Нечего оформлять.");
                return;
            }

            MessageBox.Show($"Заказ на {MainWindow.CartItems.Count} товаров успешно оформлен!");

            // Очищаем корзину после оформления
            MainWindow.CartItems.Clear();
            this.Close();
        }
    }
}