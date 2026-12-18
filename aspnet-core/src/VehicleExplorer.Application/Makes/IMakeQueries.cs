using VehicleExplorer.Domain.Aggregates.Makes;

namespace VehicleExplorer.Application.Makes
{
    /// <summary>
    /// Read side for makes. Implemented in Infrastructure (vPIC + cache).
    /// </summary>
    public interface IMakeQueries
    {
        Task<IReadOnlyList<Make>> GetAllMakesAsync(CancellationToken cancellationToken);
    }
}
