using TeamMgmtAPI.Models;

namespace TeamMgmtAPI.Services
{
    public interface ITeamManager
    {
        Task<IEnumerable<Team>> GetAllTeamsAsync();
        Task<Team?> GetTeamByIdAsync(int id);
        Task<Team> AddTeamAsync(Team team);
        Task<Team?> UpdateTeamAsync(int id, Team team);
        Task<bool> DeleteTeamAsync(int id);

        Task<decimal> GetUsedBudgetAsync(int teamId);
        Task<bool> ExistsAsync(int teamId);

        Task UpdateTeamModeAsync(int teamId, string mode, DateTime? scheduledAt, string coachUserId);
        Task<List<Team>> GetTeamsForCoachAsync(string coachUserId);

    }
}
