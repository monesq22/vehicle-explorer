using VehicleExplorer.Application.Contracts.VehicleModels.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleModels
{
    public interface IVehicleModelAppService
    {
        /// <summary>
        /// Get the models of a make for a model year, optionally filtered by vehicle type
        /// </summary>
        /// <param name="makeId"></param>
        /// <param name="input"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<VehicleModelsResultDto> GetVehicleModelsAsync(int makeId, GetVehicleModelsInput input, CancellationToken cancellationToken = default);
    }
}
