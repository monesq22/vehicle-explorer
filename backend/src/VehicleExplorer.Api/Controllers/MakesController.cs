using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Services;

namespace VehicleExplorer.Api.Controllers;

[ApiController]
[Route("api/makes")]
[Produces("application/json")]
public sealed class MakesController(IVehicleCatalogService catalog) : ControllerBase
{
    public const int MinYear = 1981; // first year of the standard 17-character VIN

    /// <summary>Search car makes by name, e.g. GET /api/makes?search=hon</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MakeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchMakes(
        [FromQuery, MaxLength(50)] string? search,
        [FromQuery, Range(1, 100)] int limit = 20,
        CancellationToken ct = default)
    {
        return Ok(await catalog.SearchMakesAsync(search, limit, ct));
    }

    /// <summary>Vehicle types a make produces, e.g. GET /api/makes/448/vehicle-types</summary>
    [HttpGet("{makeId:int:min(1)}/vehicle-types")]
    [ProducesResponseType<IReadOnlyList<VehicleTypeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVehicleTypes(int makeId, CancellationToken ct)
    {
        return Ok(await catalog.GetVehicleTypesAsync(makeId, ct));
    }

    /// <summary>
    /// Models for a make and model year, optionally filtered by vehicle type,
    /// e.g. GET /api/makes/474/models?year=2015&amp;vehicleType=Passenger%20Car
    /// </summary>
    [HttpGet("{makeId:int:min(1)}/models")]
    [ProducesResponseType<ModelsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetModels(
        int makeId,
        [FromQuery, Required] int? year,
        [FromQuery, MaxLength(100)] string? vehicleType,
        CancellationToken ct)
    {
        var maxYear = DateTime.UtcNow.Year + 1;
        if (year < MinYear || year > maxYear)
        {
            ModelState.AddModelError(nameof(year), $"Year must be between {MinYear} and {maxYear}.");
            return ValidationProblem(ModelState);
        }

        var models = await catalog.GetModelsAsync(makeId, year!.Value, vehicleType, ct);
        return Ok(new ModelsResponse(makeId, year.Value, vehicleType, models.Count, models));
    }
}
