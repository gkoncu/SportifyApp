namespace Sportify.Api.DTOs.Document;

public sealed class DocumentListDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public int? UserId { get; set; }
    public int? ClassId { get; set; }
    public DateTime UploadedAt { get; set; }
}

public sealed class DocumentDetailDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public string? Url { get; set; }        // depolama linki
    public int? UserId { get; set; }
    public int? ClassId { get; set; }
    public DateTime UploadedAt { get; set; }
    public string? Note { get; set; }
}

public sealed class DocumentCreateDto
{
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public int? UserId { get; set; }
    public int? ClassId { get; set; }
    public string? Note { get; set; }
}

public sealed class DocumentUpdateDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public int? UserId { get; set; }
    public int? ClassId { get; set; }
    public string? Note { get; set; }
}
