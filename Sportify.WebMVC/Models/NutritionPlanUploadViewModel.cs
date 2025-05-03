using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Sportify.WebMVC.Models
{
    public class NutritionPlanUploadViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Team { get; set; } = string.Empty;

        [Required]
        public IFormFile PdfFile { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public string? ExistingFilePath { get; set; }
        public string? ExistingFileName { get; set; }
    }
}
