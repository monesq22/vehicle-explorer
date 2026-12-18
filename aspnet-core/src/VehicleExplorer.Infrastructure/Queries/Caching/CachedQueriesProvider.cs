using Microsoft.Extensions.Caching.Memory;

namespace VehicleExplorer.Infrastructure.Queries.Caching
{
    /// <summary>
    /// Base for the Cached*Queries decorators.
    /// The cache stores the running Task, so when many requests miss at the same time vPIC is still called once.
    /// Failed calls are removed from the cache so the next request tries again.
    /// </summary>
    public abstract class CachedQueriesProvider
    {
        private readonly IMemoryCache _memoryCache;

        protected CachedQueriesProvider(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        protected async Task<T> GetOrAddAsync<T>(string cacheKey, TimeSpan duration, Func<CancellationToken, Task<T>> getFromSource, CancellationToken cancellationToken)
        {
            var lazyValue = _memoryCache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = duration;

                // The shared call is not tied to the first caller's token: if that caller leaves,
                // the others waiting for the same data should still get it.
                return new Lazy<Task<T>>(() => getFromSource(CancellationToken.None));
            })!;

            try
            {
                return await lazyValue.Value.WaitAsync(cancellationToken);
            }
            catch when (!cancellationToken.IsCancellationRequested)
            {
                _memoryCache.Remove(cacheKey);
                throw;
            }
        }
    }
}
