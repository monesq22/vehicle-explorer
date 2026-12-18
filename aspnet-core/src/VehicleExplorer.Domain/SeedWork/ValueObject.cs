namespace VehicleExplorer.Domain.SeedWork
{
    /// <summary>
    /// Base class for value objects: equality is based on the values, not on an identity.
    /// </summary>
    public abstract class ValueObject : IEquatable<ValueObject>
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public bool Equals(ValueObject? other)
        {
            if (other is null || other.GetType() != GetType())
                return false;

            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override bool Equals(object? obj) => Equals(obj as ValueObject);

        public override int GetHashCode() =>
            GetEqualityComponents().Aggregate(17, (hash, component) => HashCode.Combine(hash, component));
    }
}
