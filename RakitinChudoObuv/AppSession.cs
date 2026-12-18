using RakitinChudoObuv.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RakitinChudoObuv
{
    public class CartItem
    {
        public ItogProduct Product { get; set; } = null!;
        public decimal Size { get; set; }
        public int Amount { get; set; }
        public decimal UnitPriceWithDiscount { get; set; }
        public decimal TotalPrice => UnitPriceWithDiscount * Amount;
    }

    public static class AppSession
    {
        public static ItogUser? CurrentUser { get; set; }

        public static bool IsGuest => CurrentUser == null;
        public static bool IsClient => CurrentUser != null && CurrentUser.RoleId == 1;
        public static bool IsAdmin => CurrentUser != null && CurrentUser.RoleId == 2;
        public static bool IsManager => CurrentUser != null && CurrentUser.RoleId == 3;


        public static string UserDisplayName =>
            CurrentUser == null
                ? "Гость"
                : $"{CurrentUser.Surname} {CurrentUser.Name} {CurrentUser.Patronymic}".Trim();

        public static List<CartItem> Cart { get; } = new List<CartItem>();

        public static void AddToCart(ItogProduct product, decimal size, int amount, decimal unitPrice, int maxAvailable)
        {
            var existing = Cart.FirstOrDefault(c => c.Product.ProductId == product.ProductId && c.Size == size);
            if (existing != null)
            {
                existing.Amount = System.Math.Min(existing.Amount + amount, maxAvailable);
            }
            else
            {
                Cart.Add(new CartItem
                {
                    Product = product,
                    Size = size,
                    Amount = System.Math.Min(amount, maxAvailable),
                    UnitPriceWithDiscount = unitPrice
                });
            }
        }

        public static void ClearCart() => Cart.Clear();
    }
}
