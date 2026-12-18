using VehicleExplorer.Application.Contracts.VehicleModels;
using VehicleExplorer.Application.Contracts.VehicleModels.Dto;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ParameterObjects;
using VehicleExplorer.Domain.Aggregates.VehicleModels.ValueObjects;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Application.VehicleModels
{
    public class VehicleModelAppService : IVehicleModelAppService
    {
        private readonly IVehicleModelQueries _vehicleModelQueries;
        private readonly IAppClock _appClock;

        public VehicleModelAppService(IVehicleModelQueries vehicleModelQueries, IAppClock appClock)
        {
            _vehicleModelQueries = vehicleModelQueries;
            _appClock = appClock;
        }

        public async Task<VehicleModelsResultDto> GetVehicleModelsAsync(int makeId, GetVehicleModelsInput input, CancellationToken cancellationToken = default)
        {
            // [Required] on Year is checked by the host; the domain checks the range.
            var year = ModelYear.Create(input.Year.GetValueOrDefault(), _appClock);
            var criteria = VehicleModelSearchCriteria.Create(makeId, year, input.VehicleType);

            var models = await _vehicleModelQueries.GetVehicleModelsAsync(criteria, cancellationToken);

            return new VehicleModelsResultDto
            {
                MakeId = criteria.MakeId,
                Year = criteria.Year.Value,
                VehicleType = criteria.VehicleTypeName,
                Items = models
                    .OrderBy(model => model.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(model => new VehicleModelDto
                    {
                        Id = model.Id,
                        Name = model.Name,
                        VehicleType = model.VehicleTypeName,
                    })
                    .ToList(),
            };
        }
    }
}
