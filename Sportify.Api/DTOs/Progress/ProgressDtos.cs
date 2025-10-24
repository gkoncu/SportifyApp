namespace Sportify.Api.DTOs.Progress;

public sealed class ProgressListDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = "";
}

public sealed class ProgressDetailDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = "";
    public string? Notes { get; set; }
    public int? ClassId { get; set; }
}

public sealed class ProgressCreateDto
{
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = "";
    public string? Notes { get; set; }
    public int? ClassId { get; set; }
}

public sealed class ProgressUpdateDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = "";
    public string? Notes { get; set; }
    public int? ClassId { get; set; }
}
