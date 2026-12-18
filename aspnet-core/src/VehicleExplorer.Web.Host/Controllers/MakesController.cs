using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application.Contracts.Makes;
using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.Shared.Dto;

namespace VehicleExplorer.Web.Host.Controllers
{
    [Route("api/makes")]
    public class MakesController : VehicleExplorerControllerBase
    {
        private readonly IMakeAppService _makeAppService;

        public MakesController(IMakeAppService makeAppService)
        {
            _makeAppService = makeAppService;
        }

        /// <summary>
        /// Search makes by name. Example: GET /api/makes?search=hon
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ListResultDto<MakeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public Task<ListResultDto<MakeDto>> GetMakes([FromQuery] GetMakesInput input, CancellationToken cancellationToken)
        {
            return _makeAppService.GetMakesAutoCompleteAsync(input, cancellationToken);
        }
    }
}
