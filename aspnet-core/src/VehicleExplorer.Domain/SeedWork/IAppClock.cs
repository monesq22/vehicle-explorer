namespace VehicleExplorer.Domain.SeedWork
{
    /// <summary>
    /// Abstraction over the current time so rules that depend on "today" can be tested.
    /// </summary>
    public interface IAppClock
    {
        DateTime UtcNow { get; }
    }
}
