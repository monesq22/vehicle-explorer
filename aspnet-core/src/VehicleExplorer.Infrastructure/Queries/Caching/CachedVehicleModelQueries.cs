using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries.Caching
{
    public class CachedVehicleModelQueries : CachedQueriesProvider, IVehicleModelQueries
    {
        private readonly VehicleModelQueries _vehicleModelQueries;
        private readonly VpicOptions _vpicOptions;

        public CachedVehicleModelQueries(VehicleModelQueries vehicleModelQueries, IMemoryCache memoryCache, IOptions<VpicOptions> vpicOptions)
            : base(memoryCache)
        {
            _vehicleModelQueries = vehicleModelQueries;
            _vpicOptions = vpicOptions.Value;
        }

        public Task<IReadOnlyList<VehicleModel>> GetVehicleModelsAsync(VehicleModelSearchCriteria criteria, CancellationToken cancellationToken)
        {
            var vehicleTypeKey = criteria.VehicleTypeName?.ToUpperInvariant() ?? "*";

            return GetOrAddAsync(
                $"VehicleModels:{criteria.MakeId}:{criteria.Year.Value}:{vehicleTypeKey}",
                _vpicOptions.LookupsCacheDuration,
                token => _vehicleModelQueries.GetVehicleModelsAsync(criteria, token),
                cancellationToken);
        }
    }
}
