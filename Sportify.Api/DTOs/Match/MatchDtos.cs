namespace Sportify.Api.DTOs.Match;

public sealed record MatchListDto(int Id, string Opponent, DateTime MatchDate, int? ClassId);
public sealed record MatchDetailDto(int Id, string Opponent, string? Location, DateTime MatchDate, string? Result, int? ClassId);
public sealed record MatchCreateDto(string Opponent, string? Location, DateTime MatchDate, int? ClassId);
public sealed record MatchUpdateDto(int Id, string Opponent, string? Location, DateTime MatchDate, string? Result, int? ClassId);
