using VehicleExplorer.Application.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries
{
    public class VehicleModelQueries : IVehicleModelQueries
    {
        private readonly IVpicApiClient _vpicApiClient;

        public VehicleModelQueries(IVpicApiClient vpicApiClient)
        {
            _vpicApiClient = vpicApiClient;
        }

        public async Task<IReadOnlyList<VehicleModel>> GetVehicleModelsAsync(VehicleModelSearchCriteria criteria, CancellationToken cancellationToken)
        {
            var items = await _vpicApiClient.GetModelsForMakeIdYearAsync(
                criteria.MakeId, criteria.Year.Value, criteria.VehicleTypeName, cancellationToken);

            return VpicMapper.ToVehicleModels(criteria.MakeId, items);
        }
    }
}
