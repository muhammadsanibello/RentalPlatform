namespace RentalPlatform.Application.DTOs;

public class AuthenticationResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
}
