namespace Corazon.Barro.Domain.Entities.DTOs
{
    public class BestSellerDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string? ProductImageUrl { get; set; }
        public int TotalUnitsSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
