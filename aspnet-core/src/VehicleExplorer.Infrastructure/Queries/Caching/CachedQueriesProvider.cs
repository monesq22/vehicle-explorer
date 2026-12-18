using Microsoft.Extensions.Caching.Memory;

namespace VehicleExplorer.Infrastructure.Queries.Caching
{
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

                // Cache the task itself so concurrent misses share one vPIC call.
                // Not tied to the first caller's token: others may still be waiting for it.
                return new Lazy<Task<T>>(() => getFromSource(CancellationToken.None));
            })!;

            try
            {
                return await lazyValue.Value.WaitAsync(cancellationToken);
            }
            catch when (!cancellationToken.IsCancellationRequested)
            {
                // Don't keep a failed call cached, let the next request retry.
                _memoryCache.Remove(cacheKey);
                throw;
            }
        }
    }
}
