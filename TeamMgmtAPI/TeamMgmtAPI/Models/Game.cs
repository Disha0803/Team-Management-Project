using Microsoft.AspNetCore.Identity;

namespace TeamMgmtAPI.Models
{
    public class Game
    {
        public int gameId { get; set; }
        public string name { get; set; } = default!;
        public string? coachId { get; set; } // AspNetUsers Id

        

        public ICollection<Team> Teams { get; set; } = new List<Team>();
    }
}
