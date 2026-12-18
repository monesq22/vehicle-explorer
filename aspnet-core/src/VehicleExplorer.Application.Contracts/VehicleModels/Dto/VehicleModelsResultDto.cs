using VehicleExplorer.Application.Contracts.Shared.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleModels.Dto
{
    public class VehicleModelsResultDto : ListResultDto<VehicleModelDto>
    {
        public int MakeId { get; set; }
        public int Year { get; set; }
        public string? VehicleType { get; set; }
        public int TotalCount => Items.Count;
    }
}
