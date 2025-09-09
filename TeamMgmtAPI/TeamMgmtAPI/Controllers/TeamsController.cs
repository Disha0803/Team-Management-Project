//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using TeamMgmtAPI.Models;
//using TeamMgmtAPI.Services;

//namespace TeamMgmtAPI.Controllers
//{
//    [Authorize]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TeamsController : ControllerBase
//    {
//        private readonly ITeamManager _teamManager;

//        public TeamsController(ITeamManager teamManager)
//        {
//            _teamManager = teamManager;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAll()
//        {
//            var teams = await _teamManager.GetAllTeamsAsync();
//            return Ok(teams);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> Get(int id)
//        {
//            var team = await _teamManager.GetTeamByIdAsync(id);
//            if (team == null) return NotFound();
//            return Ok(team);
//        }

//        [HttpPost]
//        [Authorize(Roles = "ADMIN")]
//        public async Task<IActionResult> Create(Team team)
//        {
//            var newTeam = await _teamManager.AddTeamAsync(team);
//            return CreatedAtAction(nameof(Get), new { id = newTeam.Id }, newTeam);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(int id, Team team)
//        {
//            var updated = await _teamManager.UpdateTeamAsync(id, team);
//            if (updated == null) return NotFound();
//            return Ok(updated);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var deleted = await _teamManager.DeleteTeamAsync(id);
//            if (!deleted) return NotFound();
//            return NoContent();
//        }
//    }
//}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TeamMgmtAPI.Models;
using TeamMgmtAPI.Services;

namespace TeamMgmtAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamManager _teamManager;

        public TeamsController(ITeamManager teamManager)
        {
            _teamManager = teamManager;
        }

        // ✅ Both USER & ADMIN can view teams
        [HttpGet]
        [Authorize(Roles = "COACH,ADMIN")]
        public async Task<IActionResult> GetAll()
        {
            var teams = await _teamManager.GetAllTeamsAsync();
            return Ok(teams);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "COACH,ADMIN,PLAYER")]
        public async Task<IActionResult> Get(int id)
        {
            var team = await _teamManager.GetTeamByIdAsync(id);
            if (team == null) return NotFound();
            return Ok(team);
        }

        // ✅ Only ADMIN can create team
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Create(Team team)
        {
            var newTeam = await _teamManager.AddTeamAsync(team);
            return CreatedAtAction(nameof(Get), new { id = newTeam.id }, newTeam);
        }

        // ✅ Only ADMIN can update team
        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Update(int id, Team team)
        {
            var updated = await _teamManager.UpdateTeamAsync(id, team);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // ✅ Only ADMIN can delete team
        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _teamManager.DeleteTeamAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [Authorize(Roles = "COACH")]
        [HttpGet("my")]
        public async Task<IActionResult> MyTeams()
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);  // now works
            if (uid == null) return Unauthorized();

            var list = await _teamManager.GetTeamsForCoachAsync(uid);
            return Ok(list);
        }


        public record ModeDto(string Mode, DateTime? ScheduledAt);

        [Authorize(Roles = "COACH")]
        [HttpPut("{teamId}/mode")]
        public async Task<IActionResult> SetMode(int teamId, ModeDto dto)
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _teamManager.UpdateTeamModeAsync(teamId, dto.Mode, dto.ScheduledAt, uid);
            return NoContent();
        }
    }
}
