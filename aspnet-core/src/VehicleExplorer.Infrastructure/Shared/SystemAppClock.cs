using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Infrastructure.Shared
{
    public class SystemAppClock : IAppClock
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
