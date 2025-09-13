namespace Sportify.Api.DTOs.Nutrition;

public sealed class NutritionPlanListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class NutritionPlanDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string PlanText { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class NutritionPlanCreateDto
{
    public string Title { get; set; } = "";
    public string PlanText { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
}

public sealed class NutritionPlanUpdateDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string PlanText { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
}
