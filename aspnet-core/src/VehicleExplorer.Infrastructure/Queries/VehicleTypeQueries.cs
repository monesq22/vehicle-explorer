using VehicleExplorer.Application.VehicleTypes;
using VehicleExplorer.Domain.Aggregates.VehicleTypes;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries
{
    public class VehicleTypeQueries : IVehicleTypeQueries
    {
        private readonly IVpicApiClient _vpicApiClient;

        public VehicleTypeQueries(IVpicApiClient vpicApiClient)
        {
            _vpicApiClient = vpicApiClient;
        }

        public async Task<IReadOnlyList<VehicleType>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken)
        {
            var items = await _vpicApiClient.GetVehicleTypesForMakeIdAsync(makeId, cancellationToken);
            return VpicMapper.ToVehicleTypes(items);
        }
    }
}
