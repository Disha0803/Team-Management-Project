using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace TeamMgmtAPI.Models;

public partial class Team
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public int maximumBudget { get; set; }
    public string mode { get; set; } = "Rest";     // Rest | Practice | Match
    public DateTime? scheduledAt { get; set; }

    [ForeignKey(nameof(Game))]
    public int gameId { get; set; }
    public Game Game { get; set; } = default!;

    public string? description { get; set; }

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
