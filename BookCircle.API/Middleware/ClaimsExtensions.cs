using System.Security.Claims;

namespace BookCircle.API.Middleware;

public static class ClaimsExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal? user)
    {
        var value = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (value is null)
            throw new UnauthorizedAccessException("User ID not found in token.");
        return Guid.Parse(value);
    }

    public static string GetUserName(this ClaimsPrincipal? user)
        => user?.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

    public static string GetRole(this ClaimsPrincipal? user)
        => user?.FindFirstValue(ClaimTypes.Role) ?? "";
}