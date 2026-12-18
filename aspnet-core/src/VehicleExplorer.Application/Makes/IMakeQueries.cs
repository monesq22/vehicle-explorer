using VehicleExplorer.Domain.Aggregates.Makes;

namespace VehicleExplorer.Application.Makes
{
    public interface IMakeQueries
    {
        Task<IReadOnlyList<Make>> GetAllMakesAsync(CancellationToken cancellationToken);
    }
}
