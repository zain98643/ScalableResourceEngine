namespace OrderingService.Domain
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid VehicleId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
