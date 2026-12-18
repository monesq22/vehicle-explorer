using System.ComponentModel.DataAnnotations;
using VehicleExplorer.Domain;

namespace VehicleExplorer.Application.Contracts.Makes.Dto
{
    public class GetMakesInput
    {
        /// <summary>Part of the make name, e.g. "hon".</summary>
        [Required]
        [StringLength(VehicleExplorerConsts.MakeSearchMaxLength, MinimumLength = VehicleExplorerConsts.MakeSearchMinLength)]
        public string Search { get; set; } = string.Empty;

        [Range(1, VehicleExplorerConsts.MakeSearchMaxResultCount)]
        public int MaxResultCount { get; set; } = VehicleExplorerConsts.MakeSearchDefaultResultCount;
    }
}
