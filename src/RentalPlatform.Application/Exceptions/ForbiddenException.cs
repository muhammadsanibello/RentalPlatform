namespace RentalPlatform.Application.Exceptions;

public class ForbiddenException : ApplicationLayerException
{
    public ForbiddenException(string message) : base(message) { }
}
