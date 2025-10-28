using System.ComponentModel.DataAnnotations;

namespace Corazon.Barro.Domain.Entities
{
    public class OrderHeader
    {
        [Key]
        public int OrderHeaderId { get; set; }
        public string UserId { get; set; }
        [Required]
        public decimal OrderTotal { get; set; }
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public string OrderStatus { get; set; }
        public string? ShippingName { get; set; }
        public string? ShippingEmail { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
