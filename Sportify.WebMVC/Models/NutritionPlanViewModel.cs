using System;

namespace Sportify.WebMVC.Models
{
    public class NutritionPlanViewModel
    {
        public int Id { get; set; }

        public string Team { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime UploadedAt { get; set; }

        public string FilePath { get; set; } = string.Empty;
        public string FileName => Path.GetFileName(FilePath);
    }
}
