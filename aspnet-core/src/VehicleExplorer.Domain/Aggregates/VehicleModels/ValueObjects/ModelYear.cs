using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Domain.Aggregates.VehicleModels.ValueObjects
{
    /// <summary>
    /// A model year between <see cref="VehicleExplorerConsts.MinModelYear"/> and next year.
    /// </summary>
    public sealed class ModelYear : ValueObject
    {
        public int Value { get; }

        private ModelYear(int value)
        {
            Value = value;
        }

        public static ModelYear Create(int value, IAppClock clock)
        {
            var maxYear = GetMaxYear(clock);

            if (value < VehicleExplorerConsts.MinModelYear || value > maxYear)
            {
                throw new BusinessException(
                    VehicleExplorerExceptionsCodes.InvalidModelYear,
                    $"Model year must be between {VehicleExplorerConsts.MinModelYear} and {maxYear}.");
            }

            return new ModelYear(value);
        }

        public static int GetMaxYear(IAppClock clock) => clock.UtcNow.Year + VehicleExplorerConsts.MaxModelYearsAhead;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }
}
