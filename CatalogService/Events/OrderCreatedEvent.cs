namespace CatalogService.Events
{
    public class OrderCreatedEvent
    {
        public Guid VehicleId { get; set; }
        public int Quantity { get; set; }
    }
}
