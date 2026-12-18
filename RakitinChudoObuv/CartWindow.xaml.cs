using RakitinChudoObuv.Data;
using RakitinChudoObuv.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RakitinChudoObuv
{
    /// <summary>
    /// Логика взаимодействия для CartWindow.xaml
    /// </summary>
    public partial class CartWindow : Window
    {
        public CartWindow()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartDataGrid.ItemsSource = null;
            CartDataGrid.ItemsSource = AppSession.Cart;
            decimal total = AppSession.Cart.Sum(c => c.TotalPrice);
            TotalSumText.Text = $"Итого: {total:N2} ₽";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is CartItem item)
            {
                AppSession.Cart.Remove(item);
                RefreshCart();
            }
        }

        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (AppSession.Cart.Count == 0 || AppSession.CurrentUser == null)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var db = new Ispp5512Context();

                foreach (var item in AppSession.Cart)
                {
                    var stock = db.ItogStockItems.FirstOrDefault(s => s.ProductId == item.Product.ProductId && s.Size == item.Size);
                    if (stock == null || stock.AvailableAmount < item.Amount)
                    {
                        MessageBox.Show($"Недостаточно товара «{item.Product.Title}» (размер {item.Size}) на складе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                var newOrder = new ItogOrder
                {
                    UserId = AppSession.CurrentUser.UserId,
                    OrderDate = DateOnly.FromDateTime(DateTime.Today)
                };
                db.ItogOrders.Add(newOrder);
                db.SaveChanges();

                foreach (var item in AppSession.Cart)
                {
                    db.ItogOrderItems.Add(new ItogOrderItem
                    {
                        OrderId = newOrder.OrderId,
                        ProductId = item.Product.ProductId,
                        Size = item.Size,
                        Amount = item.Amount
                    });

                    var stock = db.ItogStockItems.First(s => s.ProductId == item.Product.ProductId && s.Size == item.Size);
                    stock.AvailableAmount -= item.Amount;
                }

                db.SaveChanges();
                AppSession.ClearCart();
                MessageBox.Show($"Заказ №{newOrder.OrderId} успешно оформлен!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}