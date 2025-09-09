using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamMgmtAPI.Models;
using TeamMgmtAPI.Models.DTOs;

namespace TeamMgmtAPI.Controllers
{
    [ApiController, Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly TeamMgmtContext _ctx;
        private readonly UserManager<ApplicationUser> _userManager;
        public GamesController(TeamMgmtContext ctx, UserManager<ApplicationUser> userManager)
        {
            _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _ctx.Games.Include(g => g.Teams).ToListAsync());

        [HttpPost]
        [Authorize(Roles = "ADMIN")]

        public async Task<IActionResult> Create(CreateGameDTO dto)
        {
            var game = new Game
            {
                name = dto.Name,
                coachId = dto.CoachId
            };

            _ctx.Games.Add(game);
            await _ctx.SaveChangesAsync();

            return Ok(new
            {
                game.gameId,
                game.name,
                game.coachId
            });
        }

        [HttpGet("coaches")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetCoaches()
        {
            var coaches = await _userManager.GetUsersInRoleAsync("COACH");

            var result = coaches.Select(c => new {
                coachId = c.Id,
                name = c.UserName
            });

            return Ok(result);
        }



        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Update(int id, CreateGameDTO dto)
        {
            var game = await _ctx.Games.FindAsync(id);
            if (game == null) return NotFound();

            game.name = dto.Name;
            game.coachId = dto.CoachId;

            await _ctx.SaveChangesAsync();
            return Ok(new { game.gameId, game.name, game.coachId });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(int id)
        {
            var game = await _ctx.Games.FindAsync(id);
            if (game == null) return NotFound();

            _ctx.Games.Remove(game);
            await _ctx.SaveChangesAsync();

            return NoContent();
        }

    }

}
