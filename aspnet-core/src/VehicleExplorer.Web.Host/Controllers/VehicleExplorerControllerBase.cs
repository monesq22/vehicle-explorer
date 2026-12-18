using Microsoft.AspNetCore.Mvc;

namespace VehicleExplorer.Web.Host.Controllers
{
    /// <summary>
    /// Controllers stay thin: they only bind the request and call an app service.
    /// </summary>
    [ApiController]
    [Produces("application/json")]
    public abstract class VehicleExplorerControllerBase : ControllerBase
    {
    }
}
