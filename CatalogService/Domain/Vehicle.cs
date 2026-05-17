namespace CatalogService.Domain
{
    public class Vehicle
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public int Stock { get; set; }
    }
}
