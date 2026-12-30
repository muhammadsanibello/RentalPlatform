namespace RentalPlatform.Application.Exceptions;

public class ConflictException : ApplicationLayerException
{
    public ConflictException(string message) : base(message) { }
}
