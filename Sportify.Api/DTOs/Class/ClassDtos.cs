namespace Sportify.Api.DTOs.Class;

public sealed record ClassListDto(int Id, string Name, int StudentCount);
public sealed record ClassDetailDto(int Id, string Name, int CoachId, DateTime CreatedAt);
public sealed record ClassCreateDto(string Name, int CoachId);
public sealed record ClassUpdateDto(int Id, string Name, int CoachId);
