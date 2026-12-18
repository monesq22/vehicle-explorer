using VehicleExplorer.Application.Makes;
using VehicleExplorer.Domain.Aggregates.Makes;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries
{
    public class MakeQueries : IMakeQueries
    {
        private readonly IVpicApiClient _vpicApiClient;

        public MakeQueries(IVpicApiClient vpicApiClient)
        {
            _vpicApiClient = vpicApiClient;
        }

        public async Task<IReadOnlyList<Make>> GetAllMakesAsync(CancellationToken cancellationToken)
        {
            var items = await _vpicApiClient.GetAllMakesAsync(cancellationToken);
            return VpicMapper.ToMakes(items);
        }
    }
}
