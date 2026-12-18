using System.ComponentModel.DataAnnotations;
using VehicleExplorer.Domain;

namespace VehicleExplorer.Application.Contracts.VehicleModels.Dto
{
    public class GetVehicleModelsInput
    {
        [Required]
        public int? Year { get; set; }

        /// <summary>Optional, e.g. "Passenger Car". Leave empty for all types.</summary>
        [StringLength(VehicleExplorerConsts.VehicleTypeNameMaxLength)]
        public string? VehicleType { get; set; }
    }
}
