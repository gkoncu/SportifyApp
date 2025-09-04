namespace Sportify.WebMVC.Models
{
    public sealed class AttendanceItemViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = "";
        public bool Present { get; set; }
    }

    public sealed class AttendanceMarkPostModel
    {
        public int ClassId { get; set; }
        public DateTime? DateUtc { get; set; }
        public List<int> PresentIds { get; set; } = new();
    }
}
