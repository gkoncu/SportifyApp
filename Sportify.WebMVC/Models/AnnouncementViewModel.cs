namespace Sportify.WebMVC.Models
{
    public class AnnouncementViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public DateTime Date { get; set; }

        public int? ClassId { get; set; }
        public string? ClassName { get; set; }
    }
}
