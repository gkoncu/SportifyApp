namespace Sportify.Api.DTOs.Nutrition;

public sealed record NutritionPlanListDto(int Id, string Title, bool IsActive, int? ClassId, DateTime CreatedAt);
public sealed record NutritionPlanDetailDto(int Id, string Title, string PlanText, bool IsActive, int? ClassId, DateTime CreatedAt);
public sealed record NutritionPlanCreateDto(string Title, string PlanText, bool IsActive, int? ClassId);
public sealed record NutritionPlanUpdateDto(int Id, string Title, string PlanText, bool IsActive, int? ClassId);
