namespace VehicleExplorer.Domain.SeedWork
{
    /// <summary>
    /// Base class for entities: two entities are equal when they have the same type and id.
    /// </summary>
    public abstract class Entity<TKey> : IEquatable<Entity<TKey>>
        where TKey : notnull
    {
        public TKey Id { get; protected set; } = default!;

        public bool Equals(Entity<TKey>? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return GetType() == other.GetType() && EqualityComparer<TKey>.Default.Equals(Id, other.Id);
        }

        public override bool Equals(object? obj) => Equals(obj as Entity<TKey>);

        public override int GetHashCode() => HashCode.Combine(GetType(), Id);
    }
}
