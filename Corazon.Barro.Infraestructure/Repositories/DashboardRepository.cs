using Corazon.Barro.Domain.Entities.DTOs;
using Corazon.Barro.Domain.Interfaces;
using Corazon.Barro.Infraestructure.DataContext;
using Microsoft.EntityFrameworkCore;

namespace Corazon.Barro.Infraestructure.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;
        private const string PaidOrderStatus = "Paid";
        private const string PendingOrderStatus = "PendingPayment";
        private const string FailedOrderStatus = "FailedPayment";

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalSalesAsync()
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .Where(o => o.OrderStatus == PaidOrderStatus)
                .SumAsync(o => o.OrderTotal);
        }

        public async Task<int> GetTotalOrdersAsync()
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .CountAsync(o => o.OrderStatus == PaidOrderStatus);
        }

        public async Task<int> GetPendingOrdersAsync()
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .CountAsync(o => o.OrderStatus == PendingOrderStatus);
        }

        public async Task<IEnumerable<SalesDataPointDto>> GetSalesOverTimeAsync(DateTime startDate, DateTime endDate)
        {
            var adjustedEndDate = endDate.AddDays(1).AddTicks(-1);

            return await _context.OrderHeaders
                .AsNoTracking()
                .Where(o => o.OrderStatus == PaidOrderStatus &&
                            o.OrderDate >= startDate &&
                            o.OrderDate <= adjustedEndDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new SalesDataPointDto
                {
                    Date = g.Key,
                    Sales = g.Sum(o => o.OrderTotal),
                    Orders = g.Count()
                })
                .OrderBy(s => s.Date)
                .ToListAsync();
        }

        public async Task<IEnumerable<BestSellerDto>> GetBestSellersAsync(int count)
        {
            return await _context.OrderDetails
                .AsNoTracking()
                .Where(d => d.OrderHeader.OrderStatus == PaidOrderStatus)
                .GroupBy(d => new { d.ProductId, d.ProductName, d.ProductImageUrl })
                .Select(g => new BestSellerDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    ProductImageUrl = g.Key.ProductImageUrl,
                    TotalUnitsSold = g.Sum(d => d.Count),
                    TotalRevenue = g.Sum(d => d.Price * d.Count)
                })
                .OrderByDescending(b => b.TotalRevenue)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<TopCustomerDto>> GetTopCustomersAsync(int count)
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .Where(o => o.OrderStatus == PaidOrderStatus)
                .GroupBy(o => new { o.UserId, o.ShippingName, o.ShippingEmail })
                .Select(g => new TopCustomerDto
                {
                    UserId = g.Key.UserId,
                    CustomerName = g.Key.ShippingName ?? "N/A",
                    CustomerEmail = g.Key.ShippingEmail ?? "N/A",
                    TotalOrders = g.Count(),
                    TotalSpent = g.Sum(o => o.OrderTotal)
                })
                .OrderByDescending(c => c.TotalSpent)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<RecentOrderDto>> GetRecentOrdersAsync(int count)
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new RecentOrderDto
                {
                    OrderHeaderId = o.OrderHeaderId,
                    OrderDate = o.OrderDate,
                    CustomerName = o.ShippingName ?? "N/A",
                    OrderTotal = o.OrderTotal,
                    OrderStatus = o.OrderStatus
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<RecentOrderDto>> GetFailedPaymentsAsync(int count)
        {
            return await _context.OrderHeaders
                .AsNoTracking()
                .Where(o => o.OrderStatus == FailedOrderStatus)
                .OrderByDescending(o => o.OrderDate)
                .Take(count)
                .Select(o => new RecentOrderDto
                {
                    OrderHeaderId = o.OrderHeaderId,
                    OrderDate = o.OrderDate,
                    CustomerName = o.ShippingName ?? "N/A",
                    OrderTotal = o.OrderTotal,
                    OrderStatus = o.OrderStatus
                })
                .ToListAsync();
        }
    }
}
