using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models.Event
{
    public sealed class EventListItemVm
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string ClassName { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public string? Location { get; set; }
    }
    public sealed class EventViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        public string? Team { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }
    }
}
