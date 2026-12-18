using VehicleExplorer.Domain.Aggregates.Makes.ValueObjects;
using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.Makes
{
    public sealed class Make : Entity<int>
    {
        public string Name { get; private set; } = string.Empty;

        private Make() { }

        public static Make Create(int id, string name)
        {
            return new Make
            {
                Id = Guard.Positive(id, nameof(id)),
                Name = Guard.NotNullOrWhiteSpace(name, nameof(name)),
            };
        }

        public bool Matches(MakeSearchTerm term) =>
            Name.Contains(term.Value, StringComparison.OrdinalIgnoreCase);

        public int GetSearchRank(MakeSearchTerm term) =>
            Name.StartsWith(term.Value, StringComparison.OrdinalIgnoreCase) ? 0 : 1;
    }
}
