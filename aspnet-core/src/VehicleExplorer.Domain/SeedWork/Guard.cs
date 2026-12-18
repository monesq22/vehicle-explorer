namespace VehicleExplorer.Domain.SeedWork
{
    /// <summary>
    /// Small guard clauses used by entities and value objects to protect their invariants.
    /// </summary>
    public static class Guard
    {
        public static int Positive(int value, string name)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(name, value, $"{name} must be greater than zero.");

            return value;
        }

        public static string NotNullOrWhiteSpace(string? value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{name} cannot be empty.", name);

            return value.Trim();
        }
    }
}
