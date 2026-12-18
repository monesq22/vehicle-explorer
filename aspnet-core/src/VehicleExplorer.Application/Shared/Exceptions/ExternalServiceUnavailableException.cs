namespace VehicleExplorer.Application.Shared.Exceptions
{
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
