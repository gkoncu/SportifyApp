using System.Security.Claims;
using Sportify.Shared.Constants;

namespace Sportify.Infrastructure.Security;

public static class UserExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user)
        => user != null && user.IsInRole(RoleNames.Admin);

    public static bool IsCoach(this ClaimsPrincipal user)
        => user != null && user.IsInRole(RoleNames.Coach);

    public static bool IsStudent(this ClaimsPrincipal user)
        => user != null && user.IsInRole(RoleNames.Student);

    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        if (user == null) return null;
        var raw = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(raw, out var gid) ? gid : null;
    }

    public static string? GetEmail(this ClaimsPrincipal user)
    {
        if (user == null) return null;
        var email = user.FindFirst(ClaimTypes.Email)?.Value;
        return string.IsNullOrWhiteSpace(email) ? null : email;
    }
}
