using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Api.Services;
using VehicleExplorer.Api.Vpic;

namespace VehicleExplorer.Api.Tests;

public class VehicleCatalogServiceTests
{
    private readonly FakeVpicClient _vpic = new();
    private readonly VehicleCatalogService _sut;

    public VehicleCatalogServiceTests()
    {
        _sut = new VehicleCatalogService(
            _vpic,
            new MemoryCache(new MemoryCacheOptions()),
            Options.Create(new VpicOptions()));
    }

    [Fact]
    public async Task SearchMakes_puts_prefix_matches_first_and_skips_blank_names()
    {
        var result = await _sut.SearchMakesAsync("hond", 10, CancellationToken.None);

        Assert.Equal(["HONDA", "SHONDA TRAILERS"], result.Select(m => m.Name));
    }

    [Fact]
    public async Task SearchMakes_respects_limit()
    {
        var result = await _sut.SearchMakesAsync(null, 2, CancellationToken.None);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task Makes_are_fetched_from_vpic_only_once()
    {
        await _sut.SearchMakesAsync("a", 5, CancellationToken.None);
        await _sut.SearchMakesAsync("b", 5, CancellationToken.None);

        Assert.Equal(1, _vpic.MakesCalls);
    }

    [Fact]
    public async Task Failures_are_not_cached()
    {
        _vpic.Fail = true;
        await Assert.ThrowsAsync<VpicUnavailableException>(() => _sut.SearchMakesAsync("a", 5, CancellationToken.None));

        _vpic.Fail = false;
        var result = await _sut.SearchMakesAsync("toy", 5, CancellationToken.None);

        Assert.Single(result);
    }

    [Fact]
    public async Task VehicleTypes_are_deduplicated_and_sorted()
    {
        var result = await _sut.GetVehicleTypesAsync(448, CancellationToken.None);

        Assert.Equal(["Passenger Car", "Truck"], result.Select(t => t.Name));
    }

    [Fact]
    public async Task Models_drop_empty_names_and_are_sorted()
    {
        var result = await _sut.GetModelsAsync(474, 2015, "car", CancellationToken.None);

        Assert.Equal(["Accord", "Civic"], result.Select(m => m.Name));
        Assert.Equal((474, 2015, "car"), _vpic.LastModelsQuery);
    }
}
