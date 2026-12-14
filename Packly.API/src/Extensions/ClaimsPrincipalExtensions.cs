using System.Security.Claims;

namespace Packly.API.src.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetExtractedId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
}
