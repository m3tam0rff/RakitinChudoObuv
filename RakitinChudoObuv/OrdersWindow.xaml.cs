using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public class OrderRowViewModel
    {
        public ItogOrder Order { get; set; } = null!;
        public int OrderId => Order.OrderId;
        public DateOnly OrderDate => Order.OrderDate;
        public string ClientFullName => $"{Order.User.Surname} {Order.User.Name} {Order.User.Patronymic}".Trim();
        public decimal TotalSum => Order.ItogOrderItems.Sum(i => i.Amount * i.Product.Price);
    }

    public class StockOption
    {
        public ItogStockItem Stock { get; set; } = null!;
        public string Display => $"{Stock.Product.Title} | Разм. {Stock.Size:0.#} (ост. {Stock.AvailableAmount})";
    }

    public partial class OrdersWindow : Window
    {
        private OrderRowViewModel? _selectedOrder;
        private readonly List<(ItogStockItem Stock, int Amount)> _draftItems = new();

        public OrdersWindow()
        {
            InitializeComponent();
            if (AppSession.IsAdmin)
            {
                AdminDatePanel.Visibility = Visibility.Visible;
                AdminDeleteCol.Visibility = Visibility.Visible;
            }
            LoadOrders();
        }

        private void LoadOrders()
        {
            using var db = new Ispp5512Context();
            var orders = db.ItogOrders
                .Include(o => o.User)
                .Include(o => o.ItogOrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderId)
                .ToList();

            OrdersDataGrid.ItemsSource = orders.Select(o => new OrderRowViewModel { Order = o }).ToList();
        }

        private void OrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is OrderRowViewModel row)
            {
                _selectedOrder = row;
                SelectedOrderHeader.Text = $"Состав заказа №{row.OrderId} ({row.ClientFullName})";
                EditOrderDatePicker.SelectedDate = row.OrderDate.ToDateTime(TimeOnly.MinValue);
                OrderItemsDataGrid.ItemsSource = row.Order.ItogOrderItems.ToList();
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is OrderRowViewModel row)
            {
                if (MessageBox.Show($"Удалить заказ №{row.OrderId}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                using var db = new Ispp5512Context();
                var order = db.ItogOrders.Include(o => o.ItogOrderItems).FirstOrDefault(o => o.OrderId == row.OrderId);
                if (order != null)
                {
                    foreach (var item in order.ItogOrderItems)
                    {
                        var stock = db.ItogStockItems.FirstOrDefault(s => s.ProductId == item.ProductId && s.Size == item.Size);
                        if (stock != null) stock.AvailableAmount += item.Amount;
                    }
                    db.ItogOrderItems.RemoveRange(order.ItogOrderItems);
                    db.ItogOrders.Remove(order);
                    db.SaveChanges();
                }

                OrderItemsDataGrid.ItemsSource = null;
                SelectedOrderHeader.Text = "Выберите заказ из списка";
                LoadOrders();
            }
        }

        private void SaveDate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null || EditOrderDatePicker.SelectedDate == null) return;

            using var db = new Ispp5512Context();
            var order = db.ItogOrders.FirstOrDefault(o => o.OrderId == _selectedOrder.OrderId);
            if (order != null)
            {
                order.OrderDate = DateOnly.FromDateTime(EditOrderDatePicker.SelectedDate.Value);
                db.SaveChanges();
                MessageBox.Show("Дата заказа обновлена.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadOrders();
            }
        }

        private void DeleteOrderItem_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null || sender is not Button btn || btn.Tag is not ItogOrderItem item) return;

            using var db = new Ispp5512Context();
            var dbItem = db.ItogOrderItems.FirstOrDefault(oi => oi.OrderId == item.OrderId && oi.ProductId == item.ProductId && oi.Size == item.Size);
            if (dbItem != null)
            {
                var stock = db.ItogStockItems.FirstOrDefault(s => s.ProductId == dbItem.ProductId && s.Size == dbItem.Size);
                if (stock != null) stock.AvailableAmount += dbItem.Amount;

                db.ItogOrderItems.Remove(dbItem);
                db.SaveChanges();
                LoadOrders();
            }
        }

        private void NewOrderToggle_Click(object sender, RoutedEventArgs e)
        {
            OrderDetailsPanel.Visibility = Visibility.Collapsed;
            CreateOrderPanel.Visibility = Visibility.Visible;
            _draftItems.Clear();
            DraftItemsListBox.Items.Clear();

            using var db = new Ispp5512Context();
            var clients = db.ItogUsers
                .Where(u => u.RoleId == 1)
                .Select(u => new { u.UserId, FullName = $"{u.Surname} {u.Name} {u.Patronymic} ({u.Login})" })
                .ToList();

            ClientComboBox.ItemsSource = clients;
            if (clients.Count > 0) ClientComboBox.SelectedIndex = 0;

            var stocks = db.ItogStockItems.Include(s => s.Product)
                .Where(s => s.AvailableAmount > 0)
                .OrderBy(s => s.Product.Title)
                .Select(s => new StockOption { Stock = s })
                .ToList();
            StockComboBox.ItemsSource = stocks;
            if (stocks.Count > 0) StockComboBox.SelectedIndex = 0;
        }

        private void AddNewPosition_Click(object sender, RoutedEventArgs e)
        {
            if (StockComboBox.SelectedItem is not StockOption opt) return;
            if (!int.TryParse(NewAmountTextBox.Text.Trim(), out int amt) || amt <= 0 || amt > opt.Stock.AvailableAmount)
            {
                MessageBox.Show($"Укажите количество от 1 до {opt.Stock.AvailableAmount}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _draftItems.Add((opt.Stock, amt));
            DraftItemsListBox.Items.Add($"{opt.Stock.Product.Title} | Разм. {opt.Stock.Size:0.#} — {amt} шт.");
        }

        private void SaveNewOrder_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null || _draftItems.Count == 0)
            {
                MessageBox.Show("Выберите клиента и добавьте хотя бы один товар.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dynamic selectedClient = ClientComboBox.SelectedItem;
            int clientId = selectedClient.UserId;

            using var db = new Ispp5512Context();
            var order = new ItogOrder
            {
                UserId = clientId,
                OrderDate = DateOnly.FromDateTime(DateTime.Today)
            };
            db.ItogOrders.Add(order);
            db.SaveChanges();

            foreach (var (stockItem, amt) in _draftItems)
            {
                db.ItogOrderItems.Add(new ItogOrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = stockItem.ProductId,
                    Size = stockItem.Size,
                    Amount = amt
                });

                var dbStock = db.ItogStockItems.First(s => s.ProductId == stockItem.ProductId && s.Size == stockItem.Size);
                dbStock.AvailableAmount -= amt;
            }

            db.SaveChanges();
            MessageBox.Show($"Заказ №{order.OrderId} создан!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            CancelNewOrder_Click(sender, e);
            LoadOrders();
        }

        private void CancelNewOrder_Click(object sender, RoutedEventArgs e)
        {
            CreateOrderPanel.Visibility = Visibility.Collapsed;
            OrderDetailsPanel.Visibility = Visibility.Visible;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}