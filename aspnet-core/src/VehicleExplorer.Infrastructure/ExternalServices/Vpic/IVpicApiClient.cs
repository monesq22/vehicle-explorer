using VehicleExplorer.Infrastructure.ExternalServices.Vpic.Models;

namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic
{
    /// <summary>
    /// Thin HTTP wrapper over the NHTSA vPIC endpoints. No caching and no mapping here.
    /// </summary>
    public interface IVpicApiClient
    {
        Task<IReadOnlyList<VpicMakeItem>> GetAllMakesAsync(CancellationToken cancellationToken);

        Task<IReadOnlyList<VpicVehicleTypeItem>> GetVehicleTypesForMakeIdAsync(int makeId, CancellationToken cancellationToken);

        Task<IReadOnlyList<VpicModelItem>> GetModelsForMakeIdYearAsync(int makeId, int modelYear, string? vehicleType, CancellationToken cancellationToken);
    }
}
