using System;
using System.Collections.Generic;
using Sportify.Shared.Constants;

namespace Sportify.Domain.Entities;

public class Event
{
    public int Id { get; set; }

    public int? ClassId { get; set; }
    public ClassEntity? Class { get; set; }

    public EventType Type { get; set; }

    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }

    public bool IsMandatory { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }

    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public EventMatchDetail? MatchDetail { get; set; }

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
