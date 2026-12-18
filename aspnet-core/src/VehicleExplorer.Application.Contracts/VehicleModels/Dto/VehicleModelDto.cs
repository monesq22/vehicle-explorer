namespace VehicleExplorer.Application.Contracts.VehicleModels.Dto
{
    public class VehicleModelDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? VehicleType { get; set; }
    }
}
