
namespace Corazon.Barro.Domain.Entities.DTOs
{
    public class RecentOrderDto
    {
        public int OrderHeaderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal OrderTotal { get; set; }
        public string OrderStatus { get; set; }
    }
}
