namespace HoroscopoApi.Domain.Exceptions;

public sealed class ExternalServiceException : DomainException
{
    public ExternalServiceException(string message) : base(message) { }
}
