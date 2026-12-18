using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.VehicleModels
{
    /// <summary>
    /// A model of a make (e.g. Civic). The vehicle type is only known when the search was filtered by type.
    /// </summary>
    public sealed class VehicleModel : Entity<int>
    {
        public int MakeId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? VehicleTypeName { get; private set; }

        private VehicleModel() { }

        public static VehicleModel Create(int id, int makeId, string name, string? vehicleTypeName = null)
        {
            return new VehicleModel
            {
                Id = Guard.Positive(id, nameof(id)),
                MakeId = Guard.Positive(makeId, nameof(makeId)),
                Name = Guard.NotNullOrWhiteSpace(name, nameof(name)),
                VehicleTypeName = string.IsNullOrWhiteSpace(vehicleTypeName) ? null : vehicleTypeName.Trim(),
            };
        }
    }
}
