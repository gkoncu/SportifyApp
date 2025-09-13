namespace Sportify.Api.DTOs.Event;

public sealed record EventListDto(int Id, string Title, DateTime StartTime, DateTime EndTime, int? ClassId);
public sealed record EventDetailDto(int Id, string Title, string? Description, DateTime StartTime, DateTime EndTime, int? ClassId, int? CoachId);
public sealed record EventCreateDto(string Title, string? Description, DateTime StartTime, DateTime EndTime, int? ClassId, int? CoachId);
public sealed record EventUpdateDto(int Id, string Title, string? Description, DateTime StartTime, DateTime EndTime, int? ClassId, int? CoachId);
