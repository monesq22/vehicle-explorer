namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic
{
    public class VpicOptions
    {
        public const string SectionName = "Vpic";

        public string BaseUrl { get; set; } = "https://vpic.nhtsa.dot.gov/api/vehicles/";

        public TimeSpan MakesCacheDuration { get; set; } = TimeSpan.FromHours(12);

        public TimeSpan LookupsCacheDuration { get; set; } = TimeSpan.FromHours(1);

        // getallmakes returns ~12k rows and is slow; the 10s default times out.
        public TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(20);
    }
}
