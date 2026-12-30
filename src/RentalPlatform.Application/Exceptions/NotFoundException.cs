namespace RentalPlatform.Application.Exceptions;

public class NotFoundException : ApplicationLayerException
{
    public NotFoundException(string message) : base(message) { }
}