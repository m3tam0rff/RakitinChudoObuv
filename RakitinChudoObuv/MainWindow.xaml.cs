using Microsoft.EntityFrameworkCore;
using RakitinChudoObuv.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RakitinChudoObuv
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<ProductViewModel> _allProducts = [];

        public MainWindow()
        {
            InitializeComponent();
            SetupHeader();
            LoadProducts();
        }

        private void SetupHeader()
        {
            UserInfoText.Text = $"Пользователь: {AppSession.UserDisplayName}";

            // Загрузка логотипа, если он лежит в папке Images
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] possibleLogos = { "ChudoObuv.png", "ChudoObuv.ico" };

            foreach (var name in possibleLogos)
            {
                string path = System.IO.Path.Combine(baseDir, "Images", name);
                if (File.Exists(path))
                {
                    LogoImage.Source = new BitmapImage(new Uri(path, UriKind.Absolute));
                    break;
                }
            }

            if (AppSession.IsManager || AppSession.IsAdmin)
            {
                OrdersButton.Visibility = Visibility.Visible;
            }

            UpdateCartButton();
        }

        public void UpdateCartButton()
        {
            if (AppSession.IsClient && AppSession.Cart.Count > 0)
            {
                int totalItems = AppSession.Cart.Sum(c => c.Amount);
                CartButton.Content = $"Корзина ({totalItems})";
                CartButton.Visibility = Visibility.Visible;
            }
            else
            {
                CartButton.Visibility = Visibility.Collapsed;
            }
        }

        public void LoadProducts()
        {
            try
            {
                using var db = new Ispp5512Context();

                // Прошлый календарный месяц относительно текущей даты
                DateTime now = DateTime.Today;
                DateTime firstDayOfCurrentMonth = new DateTime(now.Year, now.Month, 1);
                DateOnly prevMonthStart = DateOnly.FromDateTime(firstDayOfCurrentMonth.AddMonths(-1));
                DateOnly prevMonthEnd = DateOnly.FromDateTime(firstDayOfCurrentMonth.AddDays(-1));

                // ID товаров, которые заказывали в прошлом календарном месяце
                var orderedLastMonthProductIds = db.ItogOrderItems
                    .Include(oi => oi.Order)
                    .Where(oi => oi.Order.OrderDate >= prevMonthStart && oi.Order.OrderDate <= prevMonthEnd)
                    .Select(oi => oi.ProductId)
                    .Distinct()
                    .ToHashSet();

                var products = db.ItogProducts
                    .Include(p => p.ItogStockItems)
                    .ToList();

                _allProducts = products.Select(p =>
                {
                    int totalStock = p.ItogStockItems.Sum(s => s.AvailableAmount);
                    bool hasDiscount = !orderedLastMonthProductIds.Contains(p.ProductId);
                    return new ProductViewModel(p, totalStock, hasDiscount);
                }).ToList();

                // Заполнение списка категорий ("Все категории" — первый пункт)
                var categories = new List<string> { "Все категории" };
                categories.AddRange(_allProducts
                    .Select(p => p.Product.Category)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct()
                    .OrderBy(c => c));

                string? selectedCategory = CategoryComboBox.SelectedItem as string;
                CategoryComboBox.ItemsSource = categories;
                CategoryComboBox.SelectedIndex = selectedCategory != null && categories.Contains(selectedCategory)
                    ? categories.IndexOf(selectedCategory)
                    : 0;

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки каталога:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allProducts == null || ProductsListBox == null) return;

            IEnumerable<ProductViewModel> filtered = _allProducts;

            // 1. Поиск в реальном времени
            string query = SearchTextBox?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(query))
            {
                filtered = filtered.Where(vm =>
                    (vm.Product.Title?.ToLower().Contains(query) ?? false) ||
                    (vm.Product.Description?.ToLower().Contains(query) ?? false) ||
                    (vm.Product.Manufacturer?.ToLower().Contains(query) ?? false) ||
                    (vm.Product.Material?.ToLower().Contains(query) ?? false) ||
                    (vm.Product.Category?.ToLower().Contains(query) ?? false) ||
                    (vm.Product.Subcategory?.ToLower().Contains(query) ?? false));
            }

            // 2. Фильтр по категории
            if (CategoryComboBox?.SelectedItem is string category && category != "Все категории")
            {
                filtered = filtered.Where(vm => vm.Product.Category == category);
            }

            // 3. Сортировка по итоговой цене
            int sortIndex = SortComboBox?.SelectedIndex ?? 0;
            if (sortIndex == 1)
                filtered = filtered.OrderBy(vm => vm.FinalPrice);
            else if (sortIndex == 2)
                filtered = filtered.OrderByDescending(vm => vm.FinalPrice);

            ProductsListBox.ItemsSource = filtered.ToList();
        }

        private void OpenProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductViewModel vm)
            {
                OpenProductDetails(vm);
            }
        }

        private void ProductsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ProductsListBox.SelectedItem is ProductViewModel vm)
            {
                OpenProductDetails(vm);
            }
        }

        private void OpenProductDetails(ProductViewModel vm)
        {
            // Окно карточки товара
            var detailWindow = new ProductDetailWindow(vm);
            detailWindow.Owner = this;
            detailWindow.ShowDialog();
            UpdateCartButton();
            LoadProducts();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            // Окно корзины
            var cartWindow = new CartWindow();
            cartWindow.Owner = this;
            cartWindow.ShowDialog();
            UpdateCartButton();
            LoadProducts();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            // Окно заказов менеджера/админа
            var ordersWindow = new OrdersWindow();
            ordersWindow.Owner = this;
            ordersWindow.ShowDialog();
            LoadProducts();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            AppSession.ClearCart();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}