using VehicleExplorer.Application.Contracts.Shared.Dto;

namespace VehicleExplorer.Application.Contracts.VehicleModels.Dto
{
    /// <summary>
    /// The models plus the criteria they were found with, so the UI can show what it is looking at.
    /// </summary>
    public class VehicleModelsResultDto : ListResultDto<VehicleModelDto>
    {
        public int MakeId { get; set; }
        public int Year { get; set; }
        public string? VehicleType { get; set; }
        public int TotalCount => Items.Count;
    }
}
