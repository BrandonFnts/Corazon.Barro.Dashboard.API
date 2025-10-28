
namespace Corazon.Barro.Domain.Entities.DTOs
{
    public class TopCustomerDto
    {
        public string UserId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
