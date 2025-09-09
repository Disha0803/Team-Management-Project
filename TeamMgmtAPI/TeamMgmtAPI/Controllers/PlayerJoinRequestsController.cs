using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;

namespace TeamMgmtAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerJoinRequestsController : ControllerBase
    {
        private readonly TeamMgmtContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PlayerJoinRequestsController(TeamMgmtContext context)
        {
            _context = context;
        }

        // POST: api/PlayerJoinRequests
        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] PlayerJoinRequest request)
        {
            request.Status = "Pending";
            request.RequestedAt = DateTime.UtcNow;

            _context.PlayerJoinRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(request);
        }

        // GET: api/PlayerJoinRequests
        [HttpGet]
        public async Task<IActionResult> GetRequests()
        {
            var requests = await _context.PlayerJoinRequests
                .Include(r => r.Player)
                .Include(r => r.Game)
                .Include(r => r.Team)
                .ToListAsync();

            return Ok(requests);
        }

        // PUT: api/PlayerJoinRequests/{id}/approve
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id, [FromQuery] int teamId)
        {
            var req = await _context.PlayerJoinRequests.FindAsync(id);
            if (req == null) return NotFound();

            req.Status = "Approved";
            req.TeamId = teamId;
            req.DecidedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
           
            return Ok(req);
        }

        // PUT: api/PlayerJoinRequests/{id}/reject
        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var req = await _context.PlayerJoinRequests.FindAsync(id);
            if (req == null) return NotFound();

            var player = await _context.Players.FindAsync(req.PlayerId);
            if (player != null)
            {
                _context.Players.Remove(player);   // 💡 delete player immediately
            }

            req.Status = "Rejected";
            req.DecidedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(req);
        }

    }
}
