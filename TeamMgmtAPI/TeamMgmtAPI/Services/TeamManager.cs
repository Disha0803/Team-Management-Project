using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;

namespace TeamMgmtAPI.Services
{
    public class TeamManager : ITeamManager
    {
        private readonly TeamMgmtContext _context;

        public TeamManager(TeamMgmtContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Team>> GetAllTeamsAsync()
        {
            return await _context.Teams.Include(t => t.Players).ToListAsync();
        }

        public async Task<Team?> GetTeamByIdAsync(int id)
        {
            return await _context.Teams.Include(t => t.Players)
                                       .FirstOrDefaultAsync(t => t.id == id);
        }

        public async Task<Team> AddTeamAsync(Team team)
        {
            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            return team;
        }

        public async Task<Team?> UpdateTeamAsync(int id, Team team)
        {
            var existing = await _context.Teams.FindAsync(id);
            if (existing == null) return null;

            existing.name = team.name;
            existing.maximumBudget = team.maximumBudget;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteTeamAsync(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null) return false;

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetUsedBudgetAsync(int teamId)
        {
            var team = await _context.Teams.Include(t => t.Players)
                          .FirstOrDefaultAsync(t => t.id == teamId);
            if (team == null) return 0m;
            return team.Players?.Sum(p => p.biddingPrice) ?? 0m;
        }

        public async Task<bool> ExistsAsync(int teamId)
        {
            return await _context.Teams.AnyAsync(t => t.id == teamId);
        }

        public async Task UpdateTeamModeAsync(int teamId, string mode, DateTime? scheduledAt, string coachUserId)
        {
            var team = await _context.Teams.Include(t => t.Game).FirstOrDefaultAsync(t => t.id == teamId);
            if (team == null) throw new KeyNotFoundException();

            // Coach can only edit teams in their game
            if (team.Game.coachId != coachUserId) throw new UnauthorizedAccessException();

            if (!(new[] { "Rest", "Practice", "Match" }.Contains(mode)))
                throw new ArgumentException("Invalid mode");

            team.mode = mode;
            team.scheduledAt = scheduledAt;
            await _context.SaveChangesAsync();
        }
        public async Task<List<Team>> GetTeamsForCoachAsync(string coachUserId)
        {
            return await _context.Teams
                .Include(t => t.Game)
                .Include(t => t.Players)
                .Where(t => t.Game != null && t.Game.coachId == coachUserId)
                .ToListAsync();
        }

    }
}
