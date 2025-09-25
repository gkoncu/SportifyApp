using Microsoft.AspNetCore.Identity;

namespace Sportify.Api.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? PhotoUrl { get; set; }
    }
}
