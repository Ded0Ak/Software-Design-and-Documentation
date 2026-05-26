using System.Linq;
using Xunit;
using HardwareStore.Models;
using HardwareStore.Services;

namespace HardwareStore.Tests
{
    public class CartServiceTests
    {
        [Fact]
        public void AddToCart_ShouldIncreaseCartSize_WhenProductIsValid()
        {
            var cartService = new CartService();
            var cpu = new CPU("TEST-CPU-1", "Test Ryzen", 10000, "AMD", "AM5", 8, 4.0);

            cartService.AddToCart(cpu);

            var cartItems = cartService.GetAll();
            Assert.Single(cartItems);
            Assert.Equal("TEST-CPU-1", cartItems.First().Sku);
        }

        [Fact]
        public void RemoveFromCart_ShouldNotChangeCart_WhenSkuIsInvalid()
        {
            var cartService = new CartService();
            var cpu = new CPU("TEST-CPU-1", "Test Ryzen", 10000, "AMD", "AM5", 8, 4.0);
            cartService.AddToCart(cpu);

            cartService.RemoveFromCart("INVALID-SKU-999");

            var cartItems = cartService.GetAll();
            Assert.Single(cartItems);
            Assert.Equal("TEST-CPU-1", cartItems.First().Sku);
        }
    }
}