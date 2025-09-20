using Sportify.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Security
{
    public static class UserExtensions
    {
        public static bool IsCoach(this ClaimsPrincipal user) => user.IsInRole(RoleNames.Coach);
        public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(RoleNames.Admin);

        public static Guid? GetUserId(this ClaimsPrincipal user)
        {
            var s = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(s, out var g) ? g : (Guid?)null;
        }
    }
}
