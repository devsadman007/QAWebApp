using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class VoteController : ControllerBase
{
    private readonly IVoteService _vs;
    public VoteController(IVoteService vs) { _vs = vs; }
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Vote([FromBody] VoteDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _vs.VoteAsync(dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }
}