namespace HardwareStore.Models
{
    public abstract class Product
    {
        public string Sku { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Manufacturer { get; set; }

        protected Product(string sku, string name, decimal price, string manufacturer)
        {
            Sku = sku;
            Name = name;
            Price = price;
            Manufacturer = manufacturer;
        }

        public abstract string GetDetails();
    }
}
