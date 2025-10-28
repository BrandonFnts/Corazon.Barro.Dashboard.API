using Corazon.Barro.Application.DTOs;
using Corazon.Barro.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Corazon.Barro.Dashboard.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize(Roles = "ADMIN")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        [HttpGet("kpi/totalsales")]
        public async Task<IActionResult> GetTotalSales()
        {
            var response = await _service.GetTotalSalesAsync();
            return HandleResponse(response);
        }

        [HttpGet("kpi/totalorders")]
        public async Task<IActionResult> GetTotalOrders()
        {
            var response = await _service.GetTotalOrdersAsync();
            return HandleResponse(response);
        }

        [HttpGet("kpi/pendingorders")]
        public async Task<IActionResult> GetPendingOrders()
        {
            var response = await _service.GetPendingOrdersAsync();
            return HandleResponse(response);
        }

        [HttpGet("charts/sales-over-time")]
        public async Task<IActionResult> GetSalesOverTime(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var response = await _service.GetSalesOverTimeAsync(startDate, endDate);
            return HandleResponse(response);
        }

        [HttpGet("tables/best-sellers")]
        public async Task<IActionResult> GetBestSellers([FromQuery] int count = 10)
        {
            var response = await _service.GetBestSellersAsync(count);
            return HandleResponse(response);
        }

        [HttpGet("tables/top-customers")]
        public async Task<IActionResult> GetTopCustomers([FromQuery] int count = 10)
        {
            var response = await _service.GetTopCustomersAsync(count);
            return HandleResponse(response);
        }

        [HttpGet("activity/recent-orders")]
        public async Task<IActionResult> GetRecentOrders([FromQuery] int count = 5)
        {
            var response = await _service.GetRecentOrdersAsync(count);
            return HandleResponse(response);
        }

        [HttpGet("activity/failed-payments")]
        public async Task<IActionResult> GetFailedPayments([FromQuery] int count = 5)
        {
            var response = await _service.GetFailedPaymentsAsync(count);
            return HandleResponse(response);
        }

        private IActionResult HandleResponse(ResponseDto response)
        {
            if (response.IsSuccess)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }
    }
}
