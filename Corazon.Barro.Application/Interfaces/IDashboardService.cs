using Corazon.Barro.Application.DTOs;

namespace Corazon.Barro.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<ResponseDto> GetTotalSalesAsync();
        Task<ResponseDto> GetTotalOrdersAsync();
        Task<ResponseDto> GetPendingOrdersAsync();
        Task<ResponseDto> GetSalesOverTimeAsync(DateTime startDate, DateTime endDate);
        Task<ResponseDto> GetBestSellersAsync(int count);
        Task<ResponseDto> GetTopCustomersAsync(int count);
        Task<ResponseDto> GetRecentOrdersAsync(int count);
        Task<ResponseDto> GetFailedPaymentsAsync(int count);
    }
}
