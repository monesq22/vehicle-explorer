namespace VehicleExplorer.Infrastructure.ExternalServices.Vpic
{
    public class VpicOptions
    {
        public const string SectionName = "Vpic";

        public string BaseUrl { get; set; } = "https://vpic.nhtsa.dot.gov/api/vehicles/";

        /// <summary>The full make list barely changes, so it is kept for a long time.</summary>
        public TimeSpan MakesCacheDuration { get; set; } = TimeSpan.FromHours(12);

        /// <summary>Vehicle types per make and models per make/year/type.</summary>
        public TimeSpan LookupsCacheDuration { get; set; } = TimeSpan.FromHours(1);

        /// <summary>getallmakes returns ~12k rows and vPIC can be slow, so allow more than the 10s default.</summary>
        public TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(20);
    }
}
