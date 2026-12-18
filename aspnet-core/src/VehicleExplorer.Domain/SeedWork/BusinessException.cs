namespace VehicleExplorer.Domain.SeedWork
{
    /// <summary>
    /// Thrown when a business rule is broken. The code comes from <see cref="VehicleExplorerExceptionsCodes"/>
    /// so the client can react to a specific error without parsing the message.
    /// </summary>
    public class BusinessException : Exception
    {
        public int Code { get; }

        public BusinessException(int code, string message)
            : base(message)
        {
            Code = code;
        }
    }
}
