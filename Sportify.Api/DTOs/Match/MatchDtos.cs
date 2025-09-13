namespace Sportify.Api.DTOs.Match;

public sealed class MatchListDto
{
    public int Id { get; set; }
    public string Opponent { get; set; } = "";
    public DateTime MatchDate { get; set; }
    public int? ClassId { get; set; }
}

public sealed class MatchDetailDto
{
    public int Id { get; set; }
    public string Opponent { get; set; } = "";
    public string? Location { get; set; }
    public DateTime MatchDate { get; set; }
    public string? Result { get; set; }
    public int? ClassId { get; set; }
}

public sealed class MatchCreateDto
{
    public string Opponent { get; set; } = "";
    public string? Location { get; set; }
    public DateTime MatchDate { get; set; }
    public int? ClassId { get; set; }
}

public sealed class MatchUpdateDto
{
    public int Id { get; set; }
    public string Opponent { get; set; } = "";
    public string? Location { get; set; }
    public DateTime MatchDate { get; set; }
    public string? Result { get; set; }
    public int? ClassId { get; set; }
}
