namespace Sportify.WebMVC.Models
{
    public sealed class DashboardClassListItemVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int StudentCount { get; set; }
    }

    public sealed class DashboardKpiVm
    {
        public int ActiveStudents { get; set; }
        public int ActiveClasses { get; set; }
        public int ActiveAnnouncements { get; set; }
    }

    public sealed class DashboardIndexVm
    {
        public DashboardKpiVm Kpis { get; set; } = new();
        public List<DashboardClassListItemVm> Classes { get; set; } = new();
        public List<AnnouncementViewModel> Announcements { get; set; } = new();
    }
}
