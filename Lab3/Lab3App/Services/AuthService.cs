using HardwareStore.Models;

namespace HardwareStore.Services
{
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
