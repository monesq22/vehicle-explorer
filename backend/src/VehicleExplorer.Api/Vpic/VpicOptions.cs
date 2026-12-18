namespace VehicleExplorer.Api.Vpic;

public sealed class VpicOptions
{
    public const string SectionName = "Vpic";

    public string BaseUrl { get; set; } = "https://vpic.nhtsa.dot.gov/api/vehicles/";

    /// <summary>The full make list barely changes, so it is cached for a long time.</summary>
    public TimeSpan MakesCacheDuration { get; set; } = TimeSpan.FromHours(12);

    /// <summary>Vehicle types and models per make/year.</summary>
    public TimeSpan LookupCacheDuration { get; set; } = TimeSpan.FromHours(1);
}
