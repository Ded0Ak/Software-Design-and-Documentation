using System;
using System.Collections.Generic;
using System.Linq;

namespace HardwareStore
{
    class Program
    {
        static void Main(string[] args)
        {
            var catalog = new CatalogService();
            var cart = new CartService();
            var auth = new AuthService();

            SeedCatalog(catalog);

            Customer customer = null;
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Hardware Store ===");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Continue as Guest");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        customer = HandleLogin(auth);
                        exit = true;
                        break;
                    case "2":
                        customer = auth.LoginAsGuest();
                        exit = true;
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }

            bool mainExit = false;
            while (!mainExit)
            {
                Console.WriteLine("\n=== Main Menu ===");
                Console.WriteLine("1. View Catalog");
                Console.WriteLine("2. View Cart");
                Console.WriteLine("3. Add to Cart");
                Console.WriteLine("4. Remove from Cart");
                Console.WriteLine("5. Checkout");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PrintCatalog(catalog);
                        break;
                    case "2":
                        PrintCart(cart);
                        break;
                    case "3":
                        AddToCartFlow(catalog, cart);
                        break;
                    case "4":
                        RemoveFromCartFlow(cart);
                        break;
                    case "5":
                        CheckoutFlow(customer, cart);
                        break;
                    case "0":
                        mainExit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void SeedCatalog(CatalogService catalog)
        {
            catalog.AddProduct(new CPU("AMD-R7-7800X3D", "AMD Ryzen 7 7800X3D", 16500, "AMD", "AM5", 8, 4.2));
            catalog.AddProduct(new VideoCard("NV-RTX-4070S", "Gigabyte GeForce RTX 4070 SUPER", 28500, "NVIDIA", 12, "GDDR6X", 261));
            catalog.AddProduct(new RAM("RAM-32-6000", "Kingston Fury 32GB", 5200, "Kingston", 32, "DDR5", 6000));
            catalog.AddProduct(new SSD("SSD-1TB-NVME", "Samsung 990 PRO 1TB", 4800, "Samsung", 1000, "M.2", "NVMe"));
            catalog.AddProduct(new Motherboard("MB-B650", "ASUS TUF B650-PLUS", 8200, "ASUS", "AM5", "ATX", "DDR5"));
        }

        static Customer HandleLogin(AuthService auth)
        {
            Console.Write("Email: ");
            var email = Console.ReadLine();
            Console.Write("Password: ");
            var password = Console.ReadLine();
            return auth.Login(email, password);
        }

        static void PrintCatalog(CatalogService catalog)
        {
            Console.WriteLine("\n=== Catalog ===");
            foreach (var p in catalog.GetAll())
            {
                Console.WriteLine($"{p.Sku} | {p.GetDetails()} | {p.Price} UAH");
            }
        }

        static void PrintCart(CartService cart)
        {
            Console.WriteLine("\n=== Cart ===");
            if (!cart.GetAll().Any())
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            foreach (var p in cart.GetAll())
            {
                Console.WriteLine($"{p.Sku} | {p.Name} | {p.Price} UAH");
            }
            Console.WriteLine($"Total: {cart.GetTotal()} UAH");
        }

        static void AddToCartFlow(CatalogService catalog, CartService cart)
        {
            PrintCatalog(catalog);
            Console.Write("Enter SKU to add: ");
            var sku = Console.ReadLine();
            var product = catalog.GetBySku(sku);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            cart.AddToCart(product);
            Console.WriteLine("Added to cart.");
        }

        static void RemoveFromCartFlow(CartService cart)
        {
            if (!cart.GetAll().Any())
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            PrintCart(cart);
            Console.Write("Enter SKU to remove: ");
            var sku = Console.ReadLine();
            cart.RemoveFromCart(sku);
            Console.WriteLine("Removed from cart.");
        }

        static void CheckoutFlow(Customer customer, CartService cart)
        {
            if (!cart.GetAll().Any())
            {
                Console.WriteLine("Cart is empty.");
                return;
            }

            if (customer.IsGuest)
            {
                Console.Write("Enter name: ");
                customer.Name = Console.ReadLine();
                Console.Write("Enter email: ");
                customer.Email = Console.ReadLine();
            }

            var order = new Order(customer);
            order.AddProducts(cart.GetAll());
            order.CalculateTotal();

            Console.WriteLine("\n=== Order Summary ===");
            Console.WriteLine($"Customer: {customer.Name}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Status: {order.Status}");
            Console.WriteLine($"Total: {order.TotalAmount} UAH");

            Console.Write("Proceed to payment? (y/n): ");
            var pay = Console.ReadLine();
            if (pay?.ToLower() == "y")
            {
                order.Pay();
                Console.WriteLine($"Payment successful. Status: {order.Status}");
                cart.Clear();
            }
            else
            {
                Console.WriteLine("Payment cancelled.");
            }
        }
    }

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

    public class CPU : Product
    {
        public string Socket { get; set; }
        public int CoreCount { get; set; }
        public double FrequencyGHz { get; set; }

        public CPU(string sku, string name, decimal price, string manufacturer,
                   string socket, int coreCount, double frequencyGHz)
            : base(sku, name, price, manufacturer)
        {
            Socket = socket;
            CoreCount = coreCount;
            FrequencyGHz = frequencyGHz;
        }

        public override string GetDetails()
        {
            return $"{Name} ({Socket}, {CoreCount} cores, {FrequencyGHz} GHz)";
        }
    }

    public class VideoCard : Product
    {
        public int VramCapacityGb { get; set; }
        public string VramType { get; set; }
        public int LengthMm { get; set; }

        public VideoCard(string sku, string name, decimal price, string manufacturer,
                         int vramCapacityGb, string vramType, int lengthMm)
            : base(sku, name, price, manufacturer)
        {
            VramCapacityGb = vramCapacityGb;
            VramType = vramType;
            LengthMm = lengthMm;
        }

        public override string GetDetails()
        {
            return $"{Name} ({VramCapacityGb}GB {VramType}, {LengthMm}mm)";
        }
    }

    public class RAM : Product
    {
        public int CapacityGb { get; set; }
        public string Type { get; set; }
        public int FrequencyMHz { get; set; }

        public RAM(string sku, string name, decimal price, string manufacturer,
                   int capacityGb, string type, int frequencyMHz)
            : base(sku, name, price, manufacturer)
        {
            CapacityGb = capacityGb;
            Type = type;
            FrequencyMHz = frequencyMHz;
        }

        public override string GetDetails()
        {
            return $"{Name} ({CapacityGb}GB {Type}, {FrequencyMHz} MHz)";
        }
    }

    public class SSD : Product
    {
        public int CapacityGb { get; set; }
        public string FormFactor { get; set; }
        public string Type { get; set; }

        public SSD(string sku, string name, decimal price, string manufacturer,
                   int capacityGb, string formFactor, string type)
            : base(sku, name, price, manufacturer)
        {
            CapacityGb = capacityGb;
            FormFactor = formFactor;
            Type = type;
        }

        public override string GetDetails()
        {
            return $"{Name} ({CapacityGb}GB {FormFactor} {Type})";
        }
    }

    public class Motherboard : Product
    {
        public string SocketType { get; set; }
        public string FormFactor { get; set; }
        public string RamType { get; set; }

        public Motherboard(string sku, string name, decimal price, string manufacturer,
                           string socketType, string formFactor, string ramType)
            : base(sku, name, price, manufacturer)
        {
            SocketType = socketType;
            FormFactor = formFactor;
            RamType = ramType;
        }

        public override string GetDetails()
        {
            return $"{Name} ({SocketType}, {FormFactor}, {RamType})";
        }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsGuest { get; set; }

        public Customer(int id, string name, string email, bool isGuest)
        {
            Id = id;
            Name = name;
            Email = email;
            IsGuest = isGuest;
        }

        public void Register() { }
        public void Checkout() { }
    }

    public enum OrderStatus
    {
        PendingPayment,
        Paid,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime Date { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }

        public Customer Customer { get; set; }
        public List<Product> Products { get; set; } = new();

        public Order(Customer customer)
        {
            Customer = customer;
            Date = DateTime.Now;
            Status = OrderStatus.PendingPayment;
            OrderId = new Random().Next(1000, 9999);
        }

        public void AddProducts(IEnumerable<Product> products)
        {
            Products.AddRange(products);
        }

        public void CalculateTotal()
        {
            TotalAmount = Products.Sum(p => p.Price);
        }

        public void Pay()
        {
            Status = OrderStatus.Paid;
        }
    }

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

        public void Clear() => _cart.Clear();
    }

    public class AuthService
    {
        public Customer LoginAsGuest()
        {
            return new Customer(0, "Guest", "guest@shop.com", true);
        }

        public Customer Login(string email, string password)
        {
            return new Customer(1, "Alexander", email, false);
        }
    }
}