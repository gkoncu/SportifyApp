namespace Sportify.WebMVC.Models
{
    public sealed class UserProfileVm
    {
        public string UserId { get; set; } = "";
        public string? Username { get; set; }
        public string Role { get; set; } = "";
        public string? Message { get; set; }
    }

    public sealed class DashboardClassListItemVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int StudentCount { get; set; }
    }

    public sealed class DashboardAnnouncementItemVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsActive { get; set; }
        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
    }

    public sealed class DashboardKpiVm
    {
        public int ActiveStudents { get; set; }
        public int ActiveClasses { get; set; }
        public int ActiveAnnouncements { get; set; }
    }

    public sealed class DashboardIndexVm
    {
        public UserProfileVm? Profile { get; set; }
        public DashboardKpiVm Kpis { get; set; } = new();
        public List<DashboardClassListItemVm> Classes { get; set; } = new();
        public List<AnnouncementViewModel> Announcements { get; set; } = new();
    }
}
