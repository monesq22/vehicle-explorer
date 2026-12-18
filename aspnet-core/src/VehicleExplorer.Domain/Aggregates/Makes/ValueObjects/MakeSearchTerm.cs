using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.Makes.ValueObjects
{
    /// <summary>
    /// The text a user types to find a make. Always trimmed and within the allowed length.
    /// </summary>
    public sealed class MakeSearchTerm : ValueObject
    {
        public string Value { get; }

        private MakeSearchTerm(string value)
        {
            Value = value;
        }

        public static MakeSearchTerm Create(string? value)
        {
            var term = value?.Trim() ?? string.Empty;

            if (term.Length < VehicleExplorerConsts.MakeSearchMinLength || term.Length > VehicleExplorerConsts.MakeSearchMaxLength)
            {
                throw new BusinessException(
                    VehicleExplorerExceptionsCodes.InvalidMakeSearchTerm,
                    $"Search term must be between {VehicleExplorerConsts.MakeSearchMinLength} and {VehicleExplorerConsts.MakeSearchMaxLength} characters.");
            }

            return new MakeSearchTerm(term);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value.ToUpperInvariant();
        }

        public override string ToString() => Value;
    }
}
