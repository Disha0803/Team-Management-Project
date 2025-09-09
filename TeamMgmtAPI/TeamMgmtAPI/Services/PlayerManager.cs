
using TeamMgmtAPI.Services;    // for IPlayerIdentityService
using Microsoft.AspNetCore.Identity; // only if you refer to IdentityResult here (optional)


using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;
            // for IPlayerIdentityService


namespace TeamMgmtAPI.Services
{
    public class PlayerManager : IPlayerManager
    {
        private readonly TeamMgmtContext _context;
        private readonly ITeamManager _teamManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PlayerManager(
    TeamMgmtContext context,
    ITeamManager teamManager,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _teamManager = teamManager ?? throw new ArgumentNullException(nameof(teamManager));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
        }


        // simple username generator from player name
        //private string MakeSimpleUserName(string name)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //        return $"player{Guid.NewGuid():N}".Substring(0, 12);

        //    var s = name.Trim().ToLowerInvariant();
        //    s = s.Replace(" ", "");
        //    s = s.Replace(".", "");
        //    s = s.Replace("'", "");
        //    s = s.Replace("@", "");
        //    return s;
        //}

        //private string GenerateTempPassword()
        //{
        //    return "TempP@ss123!"; // for testing; replace with secure generator in prod
        //}



        public async Task<IEnumerable<Player>> GetAllPlayersAsync()
        {
            return await _context.Players.ToListAsync();
        }

        public async Task<Player?> GetPlayerByIdAsync(int id)
        {
            return await _context.Players.FindAsync(id);
        }

        public async Task<Player> AddPlayerAsync(Player player)
        {
            if (await _context.Players.AnyAsync(p => p.name == player.name && p.teamId == player.teamId && p.id != player.id))
                throw new InvalidOperationException("A player with same name already exists in the selected team.");

            // If assigning to a team, verify budget
            if (player.teamId.HasValue)
            {
                var teamId = player.teamId.Value;
                if (!await _teamManager.ExistsAsync(teamId))
                    throw new InvalidOperationException($"Team {teamId} not found.");

                // compute existing used budget
                var used = await _teamManager.GetUsedBudgetAsync(teamId);
                var team = await _context.Teams.FindAsync(teamId);
                var newTotal = used + player.biddingPrice;
                if (newTotal > team.maximumBudget)
                    throw new InvalidOperationException($"Cannot add player. Team budget exceeded. Used={used}, NewPlayer={player.biddingPrice}, Max={team.maximumBudget}");
            }

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.Players.AddAsync(player);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return player;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<Player?> UpdatePlayerAsync(int id, Player player)
        {
            if (await _context.Players.AnyAsync(p => p.name == player.name && p.teamId == player.teamId && p.id != player.id))
                throw new InvalidOperationException("A player with same name already exists in the selected team.");
            var existing = await _context.Players.AsNoTracking().FirstOrDefaultAsync(p => p.id == id);
            if (existing == null) return null;

            // Start transaction because we may touch teams budgets
            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // If changing team or bidding price, validate budgets
                var oldTeamId = existing.teamId;
                var newTeamId = player.teamId;
                var oldBid = existing.biddingPrice;
                var newBid = player.biddingPrice;

                // if newTeamId assigned then check that team exists
                if (newTeamId.HasValue && !await _teamManager.ExistsAsync(newTeamId.Value))
                    throw new InvalidOperationException($"Team {newTeamId} not found.");

                // If moving to same team (not changing team) -> check delta budget
                if (newTeamId.HasValue)
                {
                    var team = await _context.Teams.Include(t => t.Players).FirstOrDefaultAsync(t => t.id == newTeamId.Value);
                    if (team == null) throw new InvalidOperationException($"Team {newTeamId} not found.");

                    // compute used budget excluding this player's old bid (if player currently in same team)
                    decimal usedExcludingThis = team.Players
                        .Where(p => p.id != id)
                        .Sum(p => p.biddingPrice);

                    // new total for destination team:
                    var newTotalForTeam = usedExcludingThis + newBid;
                    if (newTotalForTeam > team.maximumBudget)
                        throw new InvalidOperationException($"Cannot update player. Team budget exceeded for Team {team.id}. UsedExcludingPlayer={usedExcludingThis}, NewBid={newBid}, Max={team.maximumBudget}");
                }

                var toUpdate = await _context.Players.FindAsync(id);
                toUpdate.name = player.name;
                toUpdate.age = player.age;
                toUpdate.category = player.category;
                toUpdate.biddingPrice = player.biddingPrice;
                toUpdate.teamId = player.teamId;

                _context.Players.Update(toUpdate);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                return toUpdate;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }


        public async Task<bool> DeletePlayerAsync(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null) return false;

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<PlayerJoinRequest>> GetPendingRequestsAsync()
        {
            return await _context.PlayerJoinRequests
                .Where(r => r.Status == "Pending")
                .Include(r => r.Player)
                .Include(r => r.Game)
                .ToListAsync();
        }
        public async Task<bool> ApproveRequestAsync(int requestId, int teamId)
        {
            var req = await _context.PlayerJoinRequests.FirstOrDefaultAsync(r => r.RequestId == requestId);
            if (req == null || req.Status != "Pending") return false;

            var team = await _context.Teams.Include(t => t.Players).FirstOrDefaultAsync(t => t.id == teamId);
            var player = await _context.Players.FirstOrDefaultAsync(p => p.id == req.PlayerId);
            if (team == null || player == null) return false;

            // Budget check
            var current = team.Players.Sum(p => p.biddingPrice);
            if (current + player.biddingPrice > team.maximumBudget)
                throw new InvalidOperationException("Team budget exceeded.");

            // Approve locally
            req.TeamId = teamId;
            req.Status = "Approved";
            req.DecidedAt = DateTime.UtcNow;

            player.teamId = teamId;
            player.gameId = team.gameId;
            player.status = "Approved";

            // --- Identity: ensure PLAYER role and user ---
            // Ensure role exists
            if (!await _roleManager.RoleExistsAsync("PLAYER"))
            {
                var roleCreate = await _roleManager.CreateAsync(new IdentityRole("PLAYER"));
                if (!roleCreate.Succeeded)
                {
                    var err = string.Join("; ", roleCreate.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create PLAYER role: {err}");
                }
            }

            // Declare user variable BEFORE use
            ApplicationUser? user = null;

            // Try find by stored UserId
            if (!string.IsNullOrEmpty(player.UserId))
            {
                user = await _userManager.FindByIdAsync(player.UserId);
            }

            // Try find by generated username
            if (user == null)
            {
                var possibleUserName = MakeSimpleUserName(player.name);
                user = await _userManager.FindByNameAsync(possibleUserName);
            }


            // If still null, create new Identity user (dummy email because Player has no email)
            if (user == null)
            {
                var userName = MakeSimpleUserName(player.name);
                var email = $"{userName}@players.local";

                var newUser = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = false
                };

                // create user with a temporary password (prefer reset flow in production)
                var createResult = await _userManager.CreateAsync(newUser, GenerateTempPassword());
                if (!createResult.Succeeded)
                {
                    var err = string.Join("; ", createResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to create identity user: {err}");
                }

                user = await _userManager.FindByNameAsync(userName);
            }

            if (user == null)
                throw new InvalidOperationException("Identity user could not be created or found.");

            if (!await _userManager.IsInRoleAsync(user, "PLAYER"))
            {
                var addRoleResult = await _userManager.AddToRoleAsync(user, "PLAYER");
                if (!addRoleResult.Succeeded)
                {
                    var err = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to add PLAYER role: {err}");
                }
            }

            // Link back to Player
            if (string.IsNullOrEmpty(player.UserId))
            {
                player.UserId = user.Id;
            }

            // Persist changes to DB (player + request)
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper methods (place in same class)
        private string MakeSimpleUserName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return $"player{Guid.NewGuid():N}".Substring(0, 12);
            var s = name.Trim().ToLowerInvariant();
            s = s.Replace(" ", "");
            s = s.Replace(".", "");
            s = s.Replace("'", "");
            s = s.Replace("@", "");
            return s;
        }

        private string GenerateTempPassword()
        {
            // For dev/testing only — replace with a secure generator or password reset flow in production
            return "TempP@ss123!";
        }


        public async Task<int> CreateJoinRequestAsync(int playerId, int gameId)
        {
            var req = new PlayerJoinRequest { PlayerId = playerId, GameId = gameId };
            _context.PlayerJoinRequests.Add(req);
            await _context.SaveChangesAsync();
            return req.RequestId;
        }

        public async Task<bool> RejectRequestAsync(int requestId)
        {
            var req = await _context.PlayerJoinRequests.FirstOrDefaultAsync(r => r.RequestId == requestId);
            if (req == null || req.Status != "Pending") return false;

            req.Status = "Rejected";
            req.DecidedAt = DateTime.UtcNow;

            // Optionally mark player status = Rejected
            var player = await _context.Players.FirstOrDefaultAsync(p => p.id == req.PlayerId);
            if (player != null) player.status = "Rejected";

            await _context.SaveChangesAsync();
            return true;
        }

       


    }
}
