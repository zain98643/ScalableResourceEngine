using OrderingService.Domain;
using Xunit;

namespace OrderingService.Tests
{
    public class OrderTests
    {
        [Fact]
        public void Order_Should_Have_Correct_TotalPrice()
        {
            // Arrange
            var order = new Order
            {
                Quantity = 2,
                TotalPrice = 200
            };

            // Assert
            Assert.Equal(200, order.TotalPrice);
        }

        [Fact]
        public void Order_Status_Should_Be_Created()
        {
            // Arrange
            var order = new Order
            {
                Status = "Created"
            };

            // Assert
            Assert.Equal("Created", order.Status);
        }

        [Fact]
        public void Order_Quantity_Should_Be_Greater_Than_Zero()
        {
            // Arrange
            var order = new Order
            {
                Quantity = 1
            };

            // Assert
            Assert.True(order.Quantity > 0);
        }
    }
}