using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.VehicleTypes
{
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
