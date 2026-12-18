using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application.Makes;
using VehicleExplorer.Domain.Aggregates.Makes;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;

namespace VehicleExplorer.Infrastructure.Queries.Caching
{
    public class CachedMakeQueries : CachedQueriesProvider, IMakeQueries
    {
        private const string MakesCacheKey = "Makes:All";

        private readonly MakeQueries _makeQueries;
        private readonly VpicOptions _vpicOptions;

        public CachedMakeQueries(MakeQueries makeQueries, IMemoryCache memoryCache, IOptions<VpicOptions> vpicOptions)
            : base(memoryCache)
        {
            _makeQueries = makeQueries;
            _vpicOptions = vpicOptions.Value;
        }

        public Task<IReadOnlyList<Make>> GetAllMakesAsync(CancellationToken cancellationToken)
        {
            return GetOrAddAsync(MakesCacheKey, _vpicOptions.MakesCacheDuration, _makeQueries.GetAllMakesAsync, cancellationToken);
        }
    }
}
