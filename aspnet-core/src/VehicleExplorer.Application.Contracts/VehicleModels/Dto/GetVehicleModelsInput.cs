using System.ComponentModel.DataAnnotations;
using VehicleExplorer.Domain;

namespace VehicleExplorer.Application.Contracts.VehicleModels.Dto
{
    public class GetVehicleModelsInput
    {
        [Required]
        public int? Year { get; set; }

        [StringLength(VehicleExplorerConsts.VehicleTypeNameMaxLength)]
        public string? VehicleType { get; set; }
    }
}
