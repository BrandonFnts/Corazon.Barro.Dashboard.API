namespace Corazon.Barro.Domain.Entities.DTOs
{
    public class SalesDataPointDto
    {
        public DateTime Date { get; set; }
        public decimal Sales { get; set; }
        public int Orders { get; set; }
    }
}
