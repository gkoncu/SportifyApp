using System.Security.Claims;

namespace Sportify.Shared.Auth
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? GetStudentId(this ClaimsPrincipal user)
        {
            var raw = user?.FindFirst(CustomClaimTypes.StudentId)?.Value;
            return int.TryParse(raw, out var id) ? id : (int?)null;
        }

        public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");
        public static bool IsCoach(this ClaimsPrincipal user) => user.IsInRole("Coach");
        public static bool IsStudent(this ClaimsPrincipal user) => user.IsInRole("Student");
    }
}
