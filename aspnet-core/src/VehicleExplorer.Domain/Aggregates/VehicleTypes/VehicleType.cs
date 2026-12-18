using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.VehicleTypes
{
    /// <summary>
    /// A category of vehicle a make produces (Passenger Car, Truck, MPV, ...).
    /// </summary>
    public sealed class VehicleType : Entity<int>
    {
        public string Name { get; private set; } = string.Empty;

        private VehicleType() { }

        public static VehicleType Create(int id, string name)
        {
            return new VehicleType
            {
                Id = Guard.Positive(id, nameof(id)),
                Name = Guard.NotNullOrWhiteSpace(name, nameof(name)),
            };
        }
    }
}
