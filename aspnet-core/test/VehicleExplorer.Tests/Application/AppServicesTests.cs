using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.VehicleModels.Dto;
using VehicleExplorer.Application.Makes;
using VehicleExplorer.Application.Shared.Exceptions;
using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Application.VehicleTypes;
using VehicleExplorer.Domain.SeedWork;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;
using VehicleExplorer.Infrastructure.Queries;
using VehicleExplorer.Infrastructure.Queries.Caching;
using VehicleExplorer.Tests.Fakes;

namespace VehicleExplorer.Tests.Application
{
    /// <summary>
    /// App services wired with the real queries + cache, and a fake vPIC underneath.
    /// </summary>
    public class AppServicesTests
    {
        private readonly FakeVpicApiClient _vpic = new();
        private readonly IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        private readonly IOptions<VpicOptions> _options = Options.Create(new VpicOptions());

        private MakeAppService CreateMakeAppService() =>
            new(new CachedMakeQueries(new MakeQueries(_vpic), _cache, _options));

        [Fact]
        public async Task GetMakesAutoComplete_returns_prefix_matches_first_and_drops_dirty_rows()
        {
            var result = await CreateMakeAppService().GetMakesAutoCompleteAsync(new GetMakesInput { Search = "hond" });

            Assert.Equal(new[] { "HONDA", "SHONDA TRAILERS" }, result.Items.Select(make => make.Name));
        }

        [Fact]
        public async Task GetMakesAutoComplete_respects_max_result_count()
        {
            var result = await CreateMakeAppService().GetMakesAutoCompleteAsync(new GetMakesInput { Search = "on", MaxResultCount = 1 });

            Assert.Single(result.Items);
        }

        [Fact]
        public async Task Concurrent_requests_call_vpic_only_once()
        {
            var service = CreateMakeAppService();

            await Task.WhenAll(Enumerable.Range(0, 10)
                .Select(_ => service.GetMakesAutoCompleteAsync(new GetMakesInput { Search = "to" })));

            Assert.Equal(1, _vpic.GetAllMakesCallCount);
        }

        [Fact]
        public async Task Failures_are_not_cached()
        {
            var service = CreateMakeAppService();

            _vpic.IsDown = true;
            await Assert.ThrowsAsync<ExternalServiceUnavailableException>(
                () => service.GetMakesAutoCompleteAsync(new GetMakesInput { Search = "toy" }));

            _vpic.IsDown = false;
            var result = await service.GetMakesAutoCompleteAsync(new GetMakesInput { Search = "toy" });

            Assert.Single(result.Items);
        }

        [Fact]
        public async Task GetVehicleTypes_are_distinct_and_sorted()
        {
            var service = new VehicleTypeAppService(new CachedVehicleTypeQueries(new VehicleTypeQueries(_vpic), _cache, _options));

            var result = await service.GetVehicleTypesByMakeAsync(448);

            Assert.Equal(new[] { "Passenger Car", "Truck" }, result.Items.Select(type => type.Name));
        }

        [Fact]
        public async Task GetVehicleModels_passes_type_filter_and_sorts_by_name()
        {
            var service = new VehicleModelAppService(
                new CachedVehicleModelQueries(new VehicleModelQueries(_vpic), _cache, _options),
                new FakeAppClock(2026));

            var result = await service.GetVehicleModelsAsync(474, new GetVehicleModelsInput { Year = 2015, VehicleType = " Passenger Car " });

            Assert.Equal("Passenger Car", _vpic.LastVehicleTypeRequested);
            Assert.Equal(new[] { "Accord", "Civic" }, result.Items.Select(model => model.Name));
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2015, result.Year);
        }

        [Fact]
        public async Task GetVehicleModels_rejects_invalid_year_before_calling_vpic()
        {
            var service = new VehicleModelAppService(
                new CachedVehicleModelQueries(new VehicleModelQueries(_vpic), _cache, _options),
                new FakeAppClock(2026));

            await Assert.ThrowsAsync<BusinessException>(
                () => service.GetVehicleModelsAsync(474, new GetVehicleModelsInput { Year = 1900 }));

            Assert.Null(_vpic.LastVehicleTypeRequested);
        }
    }
}
