using VehicleExplorer.Domain.Aggregates.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects;

namespace VehicleExplorer.Application.VehicleModels
{
    public interface IVehicleModelQueries
    {
        Task<IReadOnlyList<VehicleModel>> GetVehicleModelsAsync(VehicleModelSearchCriteria criteria, CancellationToken cancellationToken);
    }
}
