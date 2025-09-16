namespace Sportify.Api.DTOs.Document;

public sealed class DocumentListDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string FileType { get; set; } = "";
    public DateTime UploadDate { get; set; }
}

public sealed class DocumentDetailDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string FileType { get; set; } = "";
    public DateTime UploadDate { get; set; }
}

public sealed class DocumentCreateDto
{
    public int UserId { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string FileType { get; set; } = "";
}

public sealed class DocumentUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FileName { get; set; } = "";
    public string FilePath { get; set; } = "";
    public string FileType { get; set; } = "";
}

public sealed class DocumentUploadDto
{
    public int UserId { get; set; }
    public IFormFile? File { get; set; }
}