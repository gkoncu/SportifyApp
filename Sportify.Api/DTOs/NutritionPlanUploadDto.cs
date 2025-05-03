using System.ComponentModel.DataAnnotations;

namespace Sportify.Api.DTOs
{
    public class NutritionPlanUploadDto
    {
        [Required, StringLength(100)]
        public string Team { get; set; } = string.Empty;

        [Required]
        public IFormFile PdfFile { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
