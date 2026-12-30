namespace RentalPlatform.Application.Exceptions;

public class UnauthenticatedException : ApplicationLayerException
{
    public UnauthenticatedException(string message) : base(message) { }
}
