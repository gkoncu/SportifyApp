namespace Sportify.Domain.Entities;

public class EventMatchDetail
{
    public int EventId { get; set; }
    public Event Event { get; set; } = default!;

    public string? OpponentName { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string? VenueAddress { get; set; }
}
