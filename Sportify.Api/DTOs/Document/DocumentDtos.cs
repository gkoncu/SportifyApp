namespace Sportify.Api.DTOs.Document;

public sealed record DocumentListDto(int Id, string FileName, string ContentType, long Size, int? UserId, int? ClassId, DateTime UploadedAt);
public sealed record DocumentDetailDto(int Id, string FileName, string ContentType, long Size, string? Url, int? UserId, int? ClassId, DateTime UploadedAt, string? Note);
public sealed record DocumentCreateDto(string FileName, string ContentType, long Size, int? UserId, int? ClassId, string? Note);
public sealed record DocumentUpdateDto(int Id, string FileName, string ContentType, long Size, int? UserId, int? ClassId, string? Note);
