using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Vpic;

namespace VehicleExplorer.Api.Services;

public interface IVehicleCatalogService
{
    Task<IReadOnlyList<MakeDto>> SearchMakesAsync(string? search, int limit, CancellationToken ct);
    Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(int makeId, CancellationToken ct);
    Task<IReadOnlyList<ModelDto>> GetModelsAsync(int makeId, int year, string? vehicleType, CancellationToken ct);
}

/// <summary>
/// Sits between the controller and vPIC: caches responses, cleans and sorts the data,
/// and does the make search in memory (vPIC has no search endpoint).
/// </summary>
public sealed class VehicleCatalogService(
    IVpicClient vpic,
    IMemoryCache cache,
    IOptions<VpicOptions> options) : IVehicleCatalogService
{
    private readonly VpicOptions _options = options.Value;

    public async Task<IReadOnlyList<MakeDto>> SearchMakesAsync(string? search, int limit, CancellationToken ct)
    {
        var makes = await GetAllMakesAsync(ct);
        var term = search?.Trim();

        if (string.IsNullOrEmpty(term))
        {
            return makes.Take(limit).ToList();
        }

        // Names that start with the term come first ("hon" -> HONDA before ...HONG...).
        return makes
            .Where(m => m.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name.StartsWith(term, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
            .Take(limit)
            .ToList();
    }

    public Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(int makeId, CancellationToken ct) =>
        GetOrCreateAsync($"types:{makeId}", _options.LookupCacheDuration, async () =>
        {
            var types = await vpic.GetVehicleTypesForMakeAsync(makeId, ct);
            return (IReadOnlyList<VehicleTypeDto>)types
                .Where(t => !string.IsNullOrWhiteSpace(t.VehicleTypeName))
                .Select(t => new VehicleTypeDto(t.VehicleTypeId, t.VehicleTypeName!.Trim()))
                .DistinctBy(t => t.Id)
                .OrderBy(t => t.Name)
                .ToList();
        });

    public Task<IReadOnlyList<ModelDto>> GetModelsAsync(int makeId, int year, string? vehicleType, CancellationToken ct)
    {
        var typeKey = vehicleType?.Trim().ToLowerInvariant() ?? "*";

        return GetOrCreateAsync($"models:{makeId}:{year}:{typeKey}", _options.LookupCacheDuration, async () =>
        {
            var models = await vpic.GetModelsAsync(makeId, year, vehicleType, ct);
            return (IReadOnlyList<ModelDto>)models
                .Where(m => !string.IsNullOrWhiteSpace(m.ModelName))
                .Select(m => new ModelDto(m.ModelId, m.ModelName!.Trim(), m.VehicleTypeName?.Trim()))
                .DistinctBy(m => m.Id)
                .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        });
    }

    private Task<IReadOnlyList<MakeDto>> GetAllMakesAsync(CancellationToken ct) =>
        GetOrCreateAsync("makes:all", _options.MakesCacheDuration, async () =>
        {
            var makes = await vpic.GetAllMakesAsync(ct);
            return (IReadOnlyList<MakeDto>)makes
                .Where(m => !string.IsNullOrWhiteSpace(m.MakeName))
                .Select(m => new MakeDto(m.MakeId, m.MakeName!.Trim()))
                .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        });

    private async Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory)
    {
        if (cache.TryGetValue(key, out T? cached) && cached is not null)
        {
            return cached;
        }

        // Errors are not cached: if vPIC fails, the exception bubbles up and the next call retries.
        var value = await factory();
        cache.Set(key, value, ttl);
        return value;
    }
}
