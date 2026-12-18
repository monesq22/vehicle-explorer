using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using VehicleExplorer.Application.Shared.Exceptions;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic.Models;

namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic
{
    public class VpicApiClient : IVpicApiClient
    {
        private const string ServiceName = "NHTSA vPIC";

        private readonly HttpClient _httpClient;
        private readonly ILogger<VpicApiClient> _logger;

        public VpicApiClient(HttpClient httpClient, ILogger<VpicApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public Task<IReadOnlyList<VpicMakeItem>> GetAllMakesAsync(CancellationToken cancellationToken)
        {
            return GetResultsAsync<VpicMakeItem>("getallmakes?format=json", cancellationToken);
        }

        public Task<IReadOnlyList<VpicVehicleTypeItem>> GetVehicleTypesForMakeIdAsync(int makeId, CancellationToken cancellationToken)
        {
            return GetResultsAsync<VpicVehicleTypeItem>($"GetVehicleTypesForMakeId/{makeId}?format=json", cancellationToken);
        }

        public Task<IReadOnlyList<VpicModelItem>> GetModelsForMakeIdYearAsync(int makeId, int modelYear, string? vehicleType, CancellationToken cancellationToken)
        {
            var url = $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{modelYear}";

            if (!string.IsNullOrWhiteSpace(vehicleType))
                url += $"/vehicletype/{Uri.EscapeDataString(vehicleType)}";

            return GetResultsAsync<VpicModelItem>($"{url}?format=json", cancellationToken);
        }

        private async Task<IReadOnlyList<T>> GetResultsAsync<T>(string url, CancellationToken cancellationToken)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<VpicResponse<T>>(url, cancellationToken);
                return response?.Results ?? new List<T>();
            }
            catch (Exception ex) when (IsUpstreamFailure(ex) && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "vPIC request failed for {Url}", url);
                throw new ExternalServiceUnavailableException(ServiceName, ex);
            }
        }

        private static bool IsUpstreamFailure(Exception ex) =>
            ex is HttpRequestException or TaskCanceledException or JsonException
                or Polly.Timeout.TimeoutRejectedException or Polly.CircuitBreaker.BrokenCircuitException;
    }
}
