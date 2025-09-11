namespace Sportify.Api.DTOs.Announcement;

public sealed record AnnouncementListDto(int Id, string Title, bool IsActive, int? ClassId, DateTime CreatedAt);
public sealed record AnnouncementDetailDto(int Id, string Title, string Content, bool IsActive, int? ClassId, DateTime CreatedAt);
public sealed record AnnouncementCreateDto(string Title, string Content, bool IsActive, int? ClassId);
public sealed record AnnouncementUpdateDto(int Id, string Title, string Content, bool IsActive, int? ClassId);
