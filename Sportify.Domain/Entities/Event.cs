using Sportify.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities;

public class Event
{
    public int Id { get; set; }

    public int? ClassId { get; set; }
    public ClassEntity? Class { get; set; }
    public bool IsActive { get; set; } = true;

    public EventType Type { get; set; }      
    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    public bool IsMandatory { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }       

    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }  

    public EventMatchDetail? MatchDetail { get; set; }

    public ICollection<EventAttendance> Attendances { get; set; } = new List<EventAttendance>();

    [Obsolete("Use StartAt/EndAt instead")]
    public DateTime EventDate { get; set; }
}
