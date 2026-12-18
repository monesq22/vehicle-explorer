using VehicleExplorer.Domain.Aggregates.VehicleTypes;

namespace VehicleExplorer.Application.VehicleTypes
{
    /// <summary>
    /// Read side for vehicle types. Implemented in Infrastructure (vPIC + cache).
    /// </summary>
    public interface IVehicleTypeQueries
    {
        Task<IReadOnlyList<VehicleType>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken);
    }
}
