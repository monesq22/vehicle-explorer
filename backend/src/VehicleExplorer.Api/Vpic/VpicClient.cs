using System.Net.Http.Json;

namespace VehicleExplorer.Api.Vpic;

public interface IVpicClient
{
    Task<IReadOnlyList<VpicMake>> GetAllMakesAsync(CancellationToken ct);
    Task<IReadOnlyList<VpicVehicleType>> GetVehicleTypesForMakeAsync(int makeId, CancellationToken ct);
    Task<IReadOnlyList<VpicModel>> GetModelsAsync(int makeId, int year, string? vehicleType, CancellationToken ct);
}

/// <summary>Thin typed HttpClient over vPIC. No caching or mapping here, just HTTP.</summary>
public sealed class VpicClient(HttpClient http, ILogger<VpicClient> logger) : IVpicClient
{
    public Task<IReadOnlyList<VpicMake>> GetAllMakesAsync(CancellationToken ct) =>
        GetResultsAsync<VpicMake>("getallmakes?format=json", ct);

    public Task<IReadOnlyList<VpicVehicleType>> GetVehicleTypesForMakeAsync(int makeId, CancellationToken ct) =>
        GetResultsAsync<VpicVehicleType>($"GetVehicleTypesForMakeId/{makeId}?format=json", ct);

    public Task<IReadOnlyList<VpicModel>> GetModelsAsync(int makeId, int year, string? vehicleType, CancellationToken ct)
    {
        var path = $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{year}";
        if (!string.IsNullOrWhiteSpace(vehicleType))
        {
            path += $"/vehicletype/{Uri.EscapeDataString(vehicleType.Trim())}";
        }

        return GetResultsAsync<VpicModel>(path + "?format=json", ct);
    }

    private async Task<IReadOnlyList<T>> GetResultsAsync<T>(string relativeUrl, CancellationToken ct)
    {
        try
        {
            var envelope = await http.GetFromJsonAsync<VpicEnvelope<T>>(relativeUrl, ct);
            return envelope?.Results ?? [];
        }
        catch (Exception ex) when ((ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
                                   && !ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "vPIC request failed: {Url}", relativeUrl);
            throw new VpicUnavailableException("The vehicle data provider is currently unavailable.", ex);
        }
    }
}

public sealed class VpicUnavailableException(string message, Exception inner) : Exception(message, inner);
