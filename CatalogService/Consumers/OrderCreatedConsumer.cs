using CatalogService.Events;
using CatalogService.Infrastructure;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly AppDbContext _context;

        public OrderCreatedConsumer(AppDbContext context)
        {
            _context = context;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var message = context.Message;

            Console.WriteLine($"Order received for Vehicle: {message.VehicleId}");

            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v => v.Id == message.VehicleId);

            if (vehicle != null)
            {
                vehicle.Stock -= message.Quantity;

                if (vehicle.Stock < 0)
                    vehicle.Stock = 0;

                await _context.SaveChangesAsync();

                Console.WriteLine($"Stock updated. New stock: {vehicle.Stock}");
            }
            else
            {
                Console.WriteLine("Vehicle not found.");
            }
        }
    }
}