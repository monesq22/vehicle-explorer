using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Application.Contracts.VehicleTypes.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleTypes
{
    public interface IVehicleTypeAppService
    {
        /// <summary>
        /// Get the vehicle types a make produces
        /// </summary>
        /// <param name="makeId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<ListResultDto<VehicleTypeDto>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken = default);
    }
}
