using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities;

public class Event
{
    public int Id { get; set; }

    public string? Team { get; set; }
    public string Title { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
