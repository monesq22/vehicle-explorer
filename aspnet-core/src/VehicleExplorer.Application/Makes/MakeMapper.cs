using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Domain.Aggregates.Makes;

namespace VehicleExplorer.Application.Makes
{
    internal static class MakeMapper
    {
        public static MakeDto ToDto(this Make make) => new()
        {
            Id = make.Id,
            Name = make.Name,
        };
    }
}
