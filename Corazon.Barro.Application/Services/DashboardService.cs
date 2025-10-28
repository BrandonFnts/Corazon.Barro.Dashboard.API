using Corazon.Barro.Application.DTOs;
using Corazon.Barro.Application.Interfaces;
using Corazon.Barro.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Corazon.Barro.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _repository;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            IDashboardRepository repository,
            ILogger<DashboardService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ResponseDto> GetTotalSalesAsync()
        {
            return await ExecuteAsync(
                async () => await _repository.GetTotalSalesAsync(),
                nameof(GetTotalSalesAsync)
            );
        }

        public async Task<ResponseDto> GetTotalOrdersAsync()
        {
            return await ExecuteAsync(
                async () => await _repository.GetTotalOrdersAsync(),
                nameof(GetTotalOrdersAsync)
            );
        }

        public async Task<ResponseDto> GetPendingOrdersAsync()
        {
            return await ExecuteAsync(
                async () => await _repository.GetPendingOrdersAsync(),
                nameof(GetPendingOrdersAsync)
            );
        }

        public async Task<ResponseDto> GetSalesOverTimeAsync(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
            {
                _logger.LogWarning("Validación fallida en {Method}: La fecha de finalización es anterior a la de inicio.", nameof(GetSalesOverTimeAsync));
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "La fecha de finalización no puede ser anterior a la fecha de inicio."
                };
            }

            return await ExecuteAsync(
                async () => await _repository.GetSalesOverTimeAsync(startDate, endDate),
                nameof(GetSalesOverTimeAsync)
            );
        }

        public async Task<ResponseDto> GetBestSellersAsync(int count)
        {
            if (count <= 0)
            {
                return CreateInvalidCountResponse(count, nameof(GetBestSellersAsync));
            }

            return await ExecuteAsync(
                async () => await _repository.GetBestSellersAsync(count),
                nameof(GetBestSellersAsync)
            );
        }

        public async Task<ResponseDto> GetTopCustomersAsync(int count)
        {
            if (count <= 0)
            {
                return CreateInvalidCountResponse(count, nameof(GetTopCustomersAsync));
            }

            return await ExecuteAsync(
                async () => await _repository.GetTopCustomersAsync(count),
                nameof(GetTopCustomersAsync)
            );
        }

        public async Task<ResponseDto> GetRecentOrdersAsync(int count)
        {
            if (count <= 0)
            {
                return CreateInvalidCountResponse(count, nameof(GetRecentOrdersAsync));
            }

            return await ExecuteAsync(
                async () => await _repository.GetRecentOrdersAsync(count),
                nameof(GetRecentOrdersAsync)
            );
        }

        public async Task<ResponseDto> GetFailedPaymentsAsync(int count)
        {
            if (count <= 0)
            {
                return CreateInvalidCountResponse(count, nameof(GetFailedPaymentsAsync));
            }

            return await ExecuteAsync(
                async () => await _repository.GetFailedPaymentsAsync(count),
                nameof(GetFailedPaymentsAsync)
            );
        }

        private async Task<ResponseDto> ExecuteAsync<T>(Func<Task<T>> logicToExecute, string operationName)
        {
            try
            {
                T result = await logicToExecute();

                return new ResponseDto { Result = result, IsSuccess = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error en la operación: {Operation}", operationName);

                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Ocurrió un error interno al procesar la solicitud."
                };
            }
        }

        private ResponseDto CreateInvalidCountResponse(int count, string operationName)
        {
            _logger.LogWarning("Validación fallida en {Method}: el 'count' ({Count}) no es positivo.", operationName, count);
            return new ResponseDto
            {
                IsSuccess = false,
                Message = "La cantidad (count) debe ser un número positivo."
            };
        }
    }
}
