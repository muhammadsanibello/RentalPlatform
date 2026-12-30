using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Application.Constants;
using System.Security.Claims;

namespace RentalPlatform.Api.Services;

public class CurrentUserService : ICurrentUser
{
    public bool IsAuthenticated { get; }
    public int? UserId { get; }
    public bool IsAdmin { get; }

    public CurrentUserService(IHttpContextAccessor context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var httpContext = context.HttpContext;

        if (httpContext is null)
        {
            throw new InvalidOperationException("No active HTTP context.");
        }

        var identity = httpContext.User.Identity;

        IsAuthenticated = identity?.IsAuthenticated == true;

        if (!IsAuthenticated)
        {
            UserId = null;
            IsAdmin = false;

            return;
        }

        string? identifier = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(identifier, out int userId))
        {
            throw new UnauthenticatedException("The authenticated user does not have a valid integer identifier claim.");
        }

        UserId = userId;

        var roles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value);

        if (!roles.Any())
        {
            throw new UnauthenticatedException("The authenticated user does not have a role claim.");
        }

        IsAdmin = roles.Contains(AppRoles.Admin);
    }
}