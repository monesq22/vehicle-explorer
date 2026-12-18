using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Application.Contracts.VehicleTypes;
using VehicleExplorer.Application.Contracts.VehicleTypes.Dto;
using VehicleExplorer.Domain;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Application.VehicleTypes
{
    public class VehicleTypeAppService : IVehicleTypeAppService
    {
        private readonly IVehicleTypeQueries _vehicleTypeQueries;

        public VehicleTypeAppService(IVehicleTypeQueries vehicleTypeQueries)
        {
            _vehicleTypeQueries = vehicleTypeQueries;
        }

        public async Task<ListResultDto<VehicleTypeDto>> GetVehicleTypesByMakeAsync(int makeId, CancellationToken cancellationToken = default)
        {
            if (makeId <= 0)
                throw new BusinessException(VehicleExplorerExceptionsCodes.InvalidMakeId, "Make id must be greater than zero.");

            var vehicleTypes = await _vehicleTypeQueries.GetVehicleTypesByMakeAsync(makeId, cancellationToken);

            var result = vehicleTypes
                .OrderBy(type => type.Name, StringComparer.OrdinalIgnoreCase)
                .Select(type => new VehicleTypeDto { Id = type.Id, Name = type.Name })
                .ToList();

            return new ListResultDto<VehicleTypeDto>(result);
        }
    }
}
