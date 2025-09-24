using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models
{
    public sealed class AccountProfileVm
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public string? PhotoUrl { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
    }

    public sealed class EditAccountProfileVm
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = "";

        [Required, MaxLength(100)]
        public string LastName { get; set; } = "";

        [Phone]
        public string? PhoneNumber { get; set; }

        [Url]
        public string? PhotoUrl { get; set; }
    }
}
