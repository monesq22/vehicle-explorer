using VehicleExplorer.Application.Contracts.VehicleModels.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleModels
{
    public interface IVehicleModelAppService
    {
        Task<VehicleModelsResultDto> GetVehicleModelsAsync(int makeId, GetVehicleModelsInput input, CancellationToken cancellationToken = default);
    }
}
