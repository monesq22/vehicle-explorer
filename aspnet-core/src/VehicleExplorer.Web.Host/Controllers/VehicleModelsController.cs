using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application.Contracts.VehicleModels;
using VehicleExplorer.Application.Contracts.VehicleModels.Dto;

namespace VehicleExplorer.Web.Host.Controllers
{
    [Route("api/makes/{makeId:int}/models")]
    public class VehicleModelsController : VehicleExplorerControllerBase
    {
        private readonly IVehicleModelAppService _vehicleModelAppService;

        public VehicleModelsController(IVehicleModelAppService vehicleModelAppService)
        {
            _vehicleModelAppService = vehicleModelAppService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(VehicleModelsResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<VehicleModelsResultDto> GetVehicleModels(int makeId, [FromQuery] GetVehicleModelsInput input, CancellationToken cancellationToken)
        {
            return _vehicleModelAppService.GetVehicleModelsAsync(makeId, input, cancellationToken);
        }
    }
}
