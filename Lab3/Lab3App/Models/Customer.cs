namespace HardwareStore.Models
{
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
}
