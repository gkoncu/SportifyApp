namespace Sportify.Api.DTOs.Progress;

public sealed record ProgressListDto(int Id, int UserId, DateTime Date, string Title);
public sealed record ProgressDetailDto(int Id, int UserId, DateTime Date, string Title, string? Notes, int? ClassId);
public sealed record ProgressCreateDto(int UserId, DateTime Date, string Title, string? Notes, int? ClassId);
public sealed record ProgressUpdateDto(int Id, int UserId, DateTime Date, string Title, string? Notes, int? ClassId);
