using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CurrencyRates.BuildingBlocks.Auth;

public static class ClaimsPrincipalExtensions
{
    public static long GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(value, out var userId)
            ? userId
            : throw new UnauthorizedAccessException("User id claim is missing or invalid.");
    }

    public static string GetJti(this ClaimsPrincipal principal)
        => principal.FindFirstValue(JwtRegisteredClaimNames.Jti)
           ?? throw new UnauthorizedAccessException("JTI claim is missing.");

    public static DateTime GetExpiresAtUtc(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(JwtRegisteredClaimNames.Exp);

        return long.TryParse(value, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime
            : throw new UnauthorizedAccessException("Expiration claim is missing or invalid.");
    }
}
