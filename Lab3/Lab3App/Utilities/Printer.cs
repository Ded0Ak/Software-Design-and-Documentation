using System;
using HardwareStore.Models;
using HardwareStore.Services;

namespace HardwareStore.Utilities
{
    public static class Printer
    {
        public static void PrintCatalog(CatalogService catalog)
        {
            Console.WriteLine("=== Catalog ===");
            foreach (var p in catalog.GetAll())
                Console.WriteLine($"{p.Sku} | {p.GetDetails()} | {p.Price} UAH");
        }

        public static void PrintCart(CartService cart)
        {
            Console.WriteLine("\n=== Cart ===");
            foreach (var p in cart.GetAll())
                Console.WriteLine($"{p.Name} - {p.Price} UAH");
            Console.WriteLine($"Total: {cart.GetTotal()} UAH");
        }

        public static void PrintOrder(Order order)
        {
            Console.WriteLine("\n=== Order ===");
            Console.WriteLine($"ID: {order.OrderId}");
            Console.WriteLine($"Date: {order.Date}");
            Console.WriteLine($"Status: {order.Status}");
            Console.WriteLine($"Total: {order.TotalAmount} UAH");
        }
    }
}
