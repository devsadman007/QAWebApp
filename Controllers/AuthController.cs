using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _users;
    private readonly IJwtService _jwt;
    public AuthController(IUserService users, IJwtService jwt) { _users = users; _jwt = jwt; }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _users.RegisterAsync(dto);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new
        {
            message = r.Message,
            token = _jwt.GenerateToken(r.User!),
            user = new { id = r.User!.Id, username = r.User.Username }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _users.LoginAsync(dto);
        if (!r.Success) return Unauthorized(new { message = r.Message });
        return Ok(new
        {
            message = r.Message,
            token = _jwt.GenerateToken(r.User!),
            user = new { id = r.User!.Id, username = r.User.Username }
        });
    }
}