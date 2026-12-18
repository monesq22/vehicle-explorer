namespace VehicleExplorer.Domain.SeedWork
{
    public interface IAppClock
    {
        DateTime UtcNow { get; }
    }
}
