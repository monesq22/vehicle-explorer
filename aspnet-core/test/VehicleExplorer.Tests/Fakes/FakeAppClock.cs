using VehicleExplorer.Domain.SeedWork;

namespace VehicleExplorer.Tests.Fakes
{
    public class FakeAppClock : IAppClock
    {
        public FakeAppClock(int year)
        {
            UtcNow = new DateTime(year, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        }

        public DateTime UtcNow { get; }
    }
}
