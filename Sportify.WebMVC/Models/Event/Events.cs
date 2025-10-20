using Microsoft.AspNetCore.Mvc.Rendering;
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
        public string Title { get; set; } = "";

        [Display(Name = "Tarih"), DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [Display(Name = "Başlangıç Saati"), DataType(DataType.Time)]
        public TimeSpan StartTimeOfDay { get; set; } = new TimeSpan(18, 0, 0);

        [Display(Name = "Bitiş Saati"), DataType(DataType.Time)]
        public TimeSpan? EndTimeOfDay { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? Team { get; set; }

        public int? ClassId { get; set; }    
        public bool IsMandatory { get; set; }
        public byte Type { get; set; } = 0;  
        public string? Notes { get; set; }
    }

    public sealed class EventCreateVm
    {
        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Sınıf")]
        [Required]
        public int SelectedClassId { get; set; }

        [Display(Name = "Zorunlu Katılım")]
        public bool IsMandatory { get; set; } = false;

        [Display(Name = "Tarih"), DataType(DataType.Date)]
        public DateTime EventDate { get; set; } = DateTime.Today;

        [Display(Name = "Başlangıç Saati"), DataType(DataType.Time)]
        public TimeSpan StartTimeOfDay { get; set; } = new TimeSpan(18, 0, 0);

        [Display(Name = "Bitiş Saati"), DataType(DataType.Time)]
        public TimeSpan? EndTimeOfDay { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public List<SelectListItem> ClassOptions { get; set; } = new();
    }

    public sealed class EventBulkGenerateVm
    {
        public int SelectedClassId { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Today;
        public int Weeks { get; set; } = 4;

        public List<int> DaysOfWeek { get; set; } = new() { 1, 3, 5 };

        public TimeSpan TimeOfDay { get; set; } = new TimeSpan(18, 0, 0);
        public int DurationMinutes { get; set; } = 60;

        public int? Type { get; set; } = 0;
        public bool IsMandatory { get; set; } = true;
        public string TitlePattern { get; set; } = "Training";

        public List<SelectListItem> ClassOptions { get; set; } = new();
        public List<SelectListItem> TypeOptions { get; set; } = new()
    {
        new("Training", "0", true),
        new("Match", "1"),
        new("Other", "2")
    };
    }

}
