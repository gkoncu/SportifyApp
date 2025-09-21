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
}
