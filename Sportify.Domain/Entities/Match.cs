using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities;

public class Match
{
    public int Id { get; set; }

    public DateTime MatchDate { get; set; }
    public string Opponent { get; set; } = null!;
    public string Score { get; set; } = "";
    public string Address { get; set; } = null!;

    public string Team { get; set; } = null!;

    public string? LogoOurTeam { get; set; }
    public string? LogoOpponent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

