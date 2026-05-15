using System.Collections.Generic;
using System.Linq;
using HardwareStore.Models;

namespace HardwareStore.Services
{
    public class CatalogService
    {
        private List<Product> _products = new();

        public void AddProduct(Product product) => _products.Add(product);

        public void RemoveProduct(string sku)
        {
            var p = _products.FirstOrDefault(x => x.Sku == sku);
            if (p != null) _products.Remove(p);
        }

        public void UpdateProduct(Product updated)
        {
            RemoveProduct(updated.Sku);
            AddProduct(updated);
        }

        public List<Product> GetAll() => _products;

        public Product GetBySku(string sku) => _products.FirstOrDefault(p => p.Sku == sku);
    }
}
