using System.Security.Claims;
using Packly.Models.Enum;

namespace Packly.API.src.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetExtractedId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);

    public static Role GetExtractedRole(this ClaimsPrincipal user) => Enum.Parse<Role>(user.FindFirstValue(ClaimTypes.Role)!, ignoreCase: true);
}
