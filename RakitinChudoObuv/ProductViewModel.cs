using RakitinChudoObuv.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RakitinChudoObuv
{
    public class ProductViewModel
    {
        public ItogProduct Product { get; }
        public int TotalStock { get; }
        public bool HasDiscount { get; }

        public ProductViewModel(ItogProduct product, int totalStock, bool hasDiscount)
        {
            Product = product;
            TotalStock = totalStock;
            HasDiscount = hasDiscount;
        }

        public string HeaderText => $"{Product.Manufacturer} | {Product.Title}";
        public string CategoryText => $"Категория: {Product.Category} ({Product.Subcategory})";
        public string StockText => $"Наличие на складе: {(TotalStock > 5 ? "много" : "мало")} ({TotalStock} шт.)";
        public string MaterialText => $"Состав: {(string.IsNullOrWhiteSpace(Product.Material) ? "не указан" : Product.Material)}";
        public string DescriptionText => string.IsNullOrWhiteSpace(Product.Description) ? "" : $"Описание: {Product.Description}";

        public decimal FinalPrice => HasDiscount ? Math.Round(Product.Price * 0.75m, 2) : Product.Price;

        public string OriginalPriceText => $"{Product.Price:N2} ₽";
        public string FinalPriceText => HasDiscount ? $"{FinalPrice:N2} ₽ (Скидка 25%)" : $"{Product.Price:N2} ₽";

        public Visibility DiscountVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        public Brush CardBackground => TotalStock <= 3
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF8080"))
            : Brushes.White;

        public ImageSource ProductImage
        {
            get
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string? fileName = Product.Photo;

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    string fullPath = Path.Combine(baseDir, "Images", fileName);
                    if (File.Exists(fullPath))
                        return LoadBitmap(fullPath);
                }

                string fallbackPath = Path.Combine(baseDir, "Images", "picture.png");
                if (File.Exists(fallbackPath))
                    return LoadBitmap(fallbackPath);

                return null!;
            }
        }

        private static BitmapImage LoadBitmap(string path)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }
    }
}