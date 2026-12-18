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
    /// Логика взаимодействия для ProductDetailWindow.xaml
    /// </summary>
    public partial class ProductDetailWindow : Window
    {
        private readonly ProductViewModel _vm;
        private List<ItogStockItem> _availableStocks = new List<ItogStockItem>();

        public ProductDetailWindow(ProductViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            LoadDetails();
        }

        private void LoadDetails()
        {
            ProductImg.Source = _vm.ProductImage;
            TitleText.Text = _vm.HeaderText;
            CategoryText.Text = _vm.CategoryText;
            MaterialText.Text = _vm.MaterialText;
            DescriptionText.Text = _vm.DescriptionText;

            if (_vm.HasDiscount)
            {
                OldPriceText.Text = _vm.OriginalPriceText;
                OldPriceText.Visibility = Visibility.Visible;
            }
            else
            {
                OldPriceText.Visibility = Visibility.Collapsed;
            }
            PriceText.Text = _vm.FinalPriceText;

            if (AppSession.IsClient)
            {
                _availableStocks = _vm.Product.ItogStockItems
                    .Where(s => s.AvailableAmount > 0)
                    .OrderBy(s => s.Size)
                    .ToList();

                if (_availableStocks.Count > 0)
                {
                    OrderBlock.Visibility = Visibility.Visible;
                    SizeComboBox.ItemsSource = _availableStocks.Select(s => $"{s.Size:0.#} (ост. {s.AvailableAmount} шт.)").ToList();
                    SizeComboBox.SelectedIndex = 0;
                }
            }
        }

        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SizeComboBox.SelectedIndex >= 0 && SizeComboBox.SelectedIndex < _availableStocks.Count)
            {
                var stock = _availableStocks[SizeComboBox.SelectedIndex];
                AvailableText.Text = $"Количество (макс. {stock.AvailableAmount}):";
            }
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (SizeComboBox.SelectedIndex < 0) return;

            var stock = _availableStocks[SizeComboBox.SelectedIndex];
            if (!int.TryParse(AmountTextBox.Text.Trim(), out int amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное количество (целое число больше 0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (amount > stock.AvailableAmount)
            {
                MessageBox.Show($"На складе доступно только {stock.AvailableAmount} шт. данного размера.", "Недостаточно товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AppSession.AddToCart(_vm.Product, stock.Size, amount, _vm.FinalPrice, stock.AvailableAmount);
            MessageBox.Show("Товар добавлен в ваш заказ!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
