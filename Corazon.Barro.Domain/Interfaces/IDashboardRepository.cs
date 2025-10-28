using Corazon.Barro.Domain.Entities.DTOs;

namespace Corazon.Barro.Domain.Interfaces
{
    public interface IDashboardRepository
    {
        Task<decimal> GetTotalSalesAsync();
        Task<int> GetTotalOrdersAsync();
        Task<int> GetPendingOrdersAsync();
        Task<IEnumerable<SalesDataPointDto>> GetSalesOverTimeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<BestSellerDto>> GetBestSellersAsync(int count);
        Task<IEnumerable<TopCustomerDto>> GetTopCustomersAsync(int count);
        Task<IEnumerable<RecentOrderDto>> GetRecentOrdersAsync(int count);
        Task<IEnumerable<RecentOrderDto>> GetFailedPaymentsAsync(int count);
    }
}
