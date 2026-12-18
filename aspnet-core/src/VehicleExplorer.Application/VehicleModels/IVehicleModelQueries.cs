using VehicleExplorer.Domain.Aggregates.VehicleModels;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects;

namespace VehicleExplorer.Application.VehicleModels
{
    /// <summary>
    /// Read side for vehicle models. Implemented in Infrastructure (vPIC + cache).
    /// </summary>
    public interface IVehicleModelQueries
    {
        Task<IReadOnlyList<VehicleModel>> GetVehicleModelsAsync(VehicleModelSearchCriteria criteria, CancellationToken cancellationToken);
    }
}
