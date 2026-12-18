using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Application.Contracts.VehicleTypes;
using VehicleExplorer.Application.Contracts.VehicleTypes.Dto;

namespace VehicleExplorer.Web.Host.Controllers
{
    [Route("api/makes/{makeId:int}/vehicle-types")]
    public class VehicleTypesController : VehicleExplorerControllerBase
    {
        private readonly IVehicleTypeAppService _vehicleTypeAppService;

        public VehicleTypesController(IVehicleTypeAppService vehicleTypeAppService)
        {
            _vehicleTypeAppService = vehicleTypeAppService;
        }

        /// <summary>
        /// Vehicle types a make produces. Example: GET /api/makes/448/vehicle-types
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ListResultDto<VehicleTypeDto>), StatusCodes.Status200OK)]
        public Task<ListResultDto<VehicleTypeDto>> GetVehicleTypes(int makeId, CancellationToken cancellationToken)
        {
            return _vehicleTypeAppService.GetVehicleTypesByMakeAsync(makeId, cancellationToken);
        }
    }
}
