using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models
{
    public sealed class AccountListItemVm
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public string? PhotoUrl { get; set; }
    }

    public sealed class AccountDetailVm
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string? PhoneNumber { get; set; }
        public string? PhotoUrl { get; set; }
    }

    public sealed class CoachDetailPageVm
    {
        public AccountDetailVm Coach { get; set; } = new();
        public List<DashboardClassListItemVm> Classes { get; set; } = new();
        public List<DashboardClassListItemVm> Unassigned { get; set; } = new();
    }

    public sealed class CreateCoachVm
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, Phone]
        public string PhoneNumber { get; set; } = "";

        [Required, MinLength(6)]
        public string Password { get; set; } = "";

        [Required, Compare(nameof(Password))]
        public string PasswordConfirm { get; set; } = "";
    }

    public sealed class RegisterResultVm
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Role { get; set; } = "";
        public string Username { get; set; } = "";
    }
}
