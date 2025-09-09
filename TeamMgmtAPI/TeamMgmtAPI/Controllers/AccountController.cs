using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel model, [FromQuery] string role = "User")
    {
        if (!ModelState.IsValid) return BadRequest("Invalid data");

        var result = await _authService.Register(model, role);
        if (!result.IsSuccess) return BadRequest(result.Message);

        return Ok(new { message = result.Message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        if (!ModelState.IsValid) return BadRequest("Invalid data");

        var result = await _authService.Login(model);
        if (!result.IsSuccess) return Unauthorized("Invalid credentials");

        return Ok(new { token = result.Token });
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Profile()
    {
        var userName = User.Identity?.Name;
        var roles = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value);
        return Ok(new { Username = userName, Roles = roles });
    }



}
