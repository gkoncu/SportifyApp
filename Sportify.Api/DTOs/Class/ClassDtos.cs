namespace Sportify.Api.DTOs.Class;

public sealed class ClassListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int StudentCount { get; set; }
}

public sealed class ClassDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Guid? CoachId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class ClassCreateDto
{
    public string Name { get; set; } = "";
    public Guid? CoachId { get; set; }
}

public sealed class ClassUpdateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Guid? CoachId { get; set; }
}
