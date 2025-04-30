using Microsoft.AspNetCore.Mvc.Rendering;

namespace Sportify.WebMVC.Models
{
    public class ChangeClassViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public int? SelectedClassId { get; set; }

        public List<SelectListItem> ClassList { get; set; } = new();
    }
}
