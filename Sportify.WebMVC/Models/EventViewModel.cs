using System.ComponentModel.DataAnnotations;

namespace Sportify.WebMVC.Models
{
    public class EventViewModel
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
