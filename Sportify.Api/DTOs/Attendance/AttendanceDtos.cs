namespace Sportify.Api.DTOs.Attendance;

public sealed record AttendanceListDto(int Id, int UserId, int ClassId, DateTime Date, bool Present);
public sealed record AttendanceDetailDto(int Id, int UserId, int ClassId, DateTime Date, bool Present, string? Note);
public sealed record AttendanceCreateDto(int UserId, int ClassId, DateTime Date, bool Present, string? Note);
public sealed record AttendanceUpdateDto(int Id, int UserId, int ClassId, DateTime Date, bool Present, string? Note);
