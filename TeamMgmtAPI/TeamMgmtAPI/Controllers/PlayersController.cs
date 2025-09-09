using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;
using TeamMgmtAPI.Services;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerManager _players;
    private readonly TeamMgmtContext _ctx;

    public PlayersController(IPlayerManager players, TeamMgmtContext ctx)
    {
        _players = players;
        _ctx = ctx;
    }

    // DTO for player registration
    public record RegisterDto(string Name, int Age, string Category, decimal BiddingPrice, int GameId);

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var player = new Player
        {
            name = dto.Name,
            age = dto.Age,
            category = dto.Category,
            biddingPrice = dto.BiddingPrice,
            gameId = dto.GameId,
            status = "Pending"
        };
        _ctx.Players.Add(player);
        await _ctx.SaveChangesAsync();

        var reqId = await _players.CreateJoinRequestAsync(player.id, dto.GameId);
        return Ok(new { playerId = player.id, requestId = reqId });
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GetAllPlayers()
    {
        var players = await _ctx.Players
            .Include(p => p.Team)
            .Include(p => p.Game)
            .ToListAsync();

        return Ok(players);
    }

    [HttpGet("team/{teamId}")]
    [Authorize(Roles = "COACH,ADMIN,PLAYER")]
    public async Task<IActionResult> GetPlayersByTeam(int teamId)
    {
        var players = await _ctx.Players
            .Where(p => p.teamId == teamId) // ✅ FIXED
            .Include(p => p.Team)
            .Include(p => p.Game)
            .ToListAsync();

        if (players.Count == 0) return NotFound("No players found for this team.");
        return Ok(players);
    }

    [HttpGet("game/{gameId}")]
    [Authorize(Roles = "COACH,ADMIN")]
    public async Task<IActionResult> GetPlayersByGame(int gameId)
    {
        var players = await _ctx.Players
            .Where(p => p.gameId == gameId)
            .Include(p => p.Team)
            .Include(p => p.Game)
            .ToListAsync();

        if (players.Count == 0) return NotFound("No players found for this game.");
        return Ok(players);
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Player dto)
    {
        var existing = await _ctx.Players.FindAsync(id);
        if (existing == null) return NotFound();

        existing.name = dto.name;
        existing.age = dto.age;
        existing.category = dto.category;
        existing.biddingPrice = dto.biddingPrice;
        existing.teamId = dto.teamId;
        existing.gameId = dto.gameId;

        await _ctx.SaveChangesAsync();
        return Ok(existing);
    }

    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _ctx.Players.FindAsync(id);
        if (existing == null) return NotFound();

        _ctx.Players.Remove(existing);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "ADMIN")]
    [HttpGet("pending-requests")]
    public async Task<IActionResult> Pending() => Ok(await _players.GetPendingRequestsAsync());

    public record ApproveDto(int TeamId);

    [Authorize(Roles = "ADMIN")]
    [HttpPut("requests/{id}/approve")]
    public async Task<IActionResult> Approve(int id, [FromBody] ApproveDto dto)
    {
        try
        {
            var ok = await _players.ApproveRequestAsync(id, dto.TeamId);
            return ok ? Ok() : BadRequest("Approval failed");
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message); // e.g., budget exceeded
        }
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPut("requests/{id}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var ok = await _players.RejectRequestAsync(id);
        return ok ? Ok() : BadRequest("Reject failed");
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _players.GetPlayerByIdAsync(id);
        return p != null ? Ok(p) : NotFound();
    }
}
