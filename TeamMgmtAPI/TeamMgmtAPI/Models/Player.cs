using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TeamMgmtAPI.Models;

public partial class Player
{
    public int id { get; set; }

    public string name { get; set; } = null!;

    public int age { get; set; }

    public string category { get; set; } = null!;

    public decimal biddingPrice { get; set; }

    public int? teamId { get; set; }

    [JsonIgnore]
    public virtual Team? Team { get; set; }
    public int? gameId { get; set; }
    public Game? Game { get; set; }

    public string status { get; set; } = "Pending";
    public string? UserId { get; set; }   // FK to AspNetUsers

}
