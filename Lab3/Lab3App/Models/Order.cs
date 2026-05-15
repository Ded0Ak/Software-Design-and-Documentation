using System;
using System.Collections.Generic;
using System.Linq;

namespace HardwareStore.Models
{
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
}
