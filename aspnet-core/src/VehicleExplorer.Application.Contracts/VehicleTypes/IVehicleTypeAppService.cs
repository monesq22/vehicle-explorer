using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Application.Contracts.VehicleTypes.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleTypes
{
    public interface IVehicleTypeAppService
    {
        Task<ListResultDto<VehicleTypeDto>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken = default);
    }
}
