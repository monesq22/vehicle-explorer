using VehicleExplorer.Domain.Aggregates.VehicleTypes;

namespace VehicleExplorer.Application.VehicleTypes
{
    public interface IVehicleTypeQueries
    {
        Task<IReadOnlyList<VehicleType>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken);
    }
}
