using TeamMgmtAPI.Models;

namespace TeamMgmtAPI.Services
{
    public interface IPlayerManager
    {
        Task<IEnumerable<Player>> GetAllPlayersAsync();
        Task<Player?> GetPlayerByIdAsync(int id);
        Task<Player> AddPlayerAsync(Player player);
        Task<Player?> UpdatePlayerAsync(int id, Player player);
        Task<bool> DeletePlayerAsync(int id);
        Task<int> CreateJoinRequestAsync(int playerId, int gameId);
        Task<List<PlayerJoinRequest>> GetPendingRequestsAsync();
        Task<bool> ApproveRequestAsync(int requestId, int teamId); // ✅ budget check here
        Task<bool> RejectRequestAsync(int requestId);

    }
}
