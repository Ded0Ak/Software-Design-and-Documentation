using System.Collections.Generic;
using System.Linq;
using HardwareStore.Models;

namespace HardwareStore.Services
{
    public class CartService
    {
        private List<Product> _cart = new();

        public void AddToCart(Product product)
        {
            if (product != null)
                _cart.Add(product);
        }

        public void RemoveFromCart(string sku)
        {
            var p = _cart.FirstOrDefault(x => x.Sku == sku);
            if (p != null) _cart.Remove(p);
        }

        public decimal GetTotal() => _cart.Sum(p => p.Price);

        public List<Product> GetAll() => _cart;
    }
}
