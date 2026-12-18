using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application.VehicleTypes;
using VehicleExplorer.Domain.Aggregates.VehicleTypes;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries.Caching
{
    public class CachedVehicleTypeQueries : CachedQueriesProvider, IVehicleTypeQueries
    {
        private readonly VehicleTypeQueries _vehicleTypeQueries;
        private readonly VpicOptions _vpicOptions;

        public CachedVehicleTypeQueries(VehicleTypeQueries vehicleTypeQueries, IMemoryCache memoryCache, IOptions<VpicOptions> vpicOptions)
            : base(memoryCache)
        {
            _vehicleTypeQueries = vehicleTypeQueries;
            _vpicOptions = vpicOptions.Value;
        }

        public Task<IReadOnlyList<VehicleType>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken)
        {
            return GetOrAddAsync(
                $"VehicleTypes:{makeId}",
                _vpicOptions.LookupsCacheDuration,
                token => _vehicleTypeQueries.GetVehicleTypesByMakeAsync(makeId, token),
                cancellationToken);
        }
    }
}
