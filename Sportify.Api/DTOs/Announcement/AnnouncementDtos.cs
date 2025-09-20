namespace Sportify.Api.DTOs.Announcement;

public sealed class AnnouncementListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
    public string? ClassName { get; set; }
    public DateTime CreatedAt { get; set; } // Entity.Date’ten map’lenir
}

public sealed class AnnouncementDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
    public DateTime CreatedAt { get; set; } // Entity.Date’ten map’lenir
}

public sealed class AnnouncementCreateDto
{
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
}

public sealed class AnnouncementUpdateDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
}
