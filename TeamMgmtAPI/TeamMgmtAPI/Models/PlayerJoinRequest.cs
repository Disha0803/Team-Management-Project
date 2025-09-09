using System;

namespace TeamMgmtAPI.Models
{
    public class PlayerJoinRequest
    {
        public int RequestId { get; set; }   // ✅ Primary Key
        public int PlayerId { get; set; }
        public int GameId { get; set; }
        public int? TeamId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DecidedAt { get; set; }

        // Navigation
        public Player Player { get; set; }
        public Game Game { get; set; }
        public Team Team { get; set; }
    }
}
