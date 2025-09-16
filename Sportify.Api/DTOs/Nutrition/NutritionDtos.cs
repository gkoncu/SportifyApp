namespace Sportify.Api.DTOs.Nutrition;

public sealed class NutritionPlanListDto
{
    public int Id { get; set; }
    public string Team { get; set; } = "";
    public string FilePath { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime UploadedAt { get; set; }
}

public sealed class NutritionPlanDetailDto
{
    public int Id { get; set; }
    public string Team { get; set; } = "";
    public string FilePath { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime UploadedAt { get; set; }
}

public sealed class NutritionPlanCreateDto
{
    public string Team { get; set; } = "";
    public string FilePath { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public sealed class NutritionPlanUpdateDto
{
    public int Id { get; set; }
    public string Team { get; set; } = "";
    public string FilePath { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public sealed class NutritionPlanUploadDto
{
    public string Team { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public IFormFile? PdfFile { get; set; }
}