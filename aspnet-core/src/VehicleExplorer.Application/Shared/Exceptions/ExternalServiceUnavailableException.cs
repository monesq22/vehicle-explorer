namespace VehicleExplorer.Application.Shared.Exceptions
{
    /// <summary>
    /// The vehicle data provider could not be reached or returned something unusable.
    /// The host turns this into a 502 so the client knows it is not its fault.
    /// </summary>
    public class ExternalServiceUnavailableException : Exception
    {
        public string ServiceName { get; }

        public ExternalServiceUnavailableException(string serviceName, Exception innerException)
            : base($"{serviceName} is currently unavailable. Please try again shortly.", innerException)
        {
            ServiceName = serviceName;
        }
    }
}
