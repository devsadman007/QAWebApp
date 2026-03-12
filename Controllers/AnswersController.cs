using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class AnswersController : ControllerBase
{
    private readonly IAnswerService _ans;
    public AnswersController(IAnswerService ans) { _ans = ans; }
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnswerCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _ans.CreateAsync(dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message, answerId = r.Answer!.Id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] AnswerUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _ans.UpdateAsync(id, dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _ans.DeleteAsync(id, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }

    [HttpPost("{id}/accept")]
    public async Task<IActionResult> Accept(int id)
    {
        var r = await _ans.AcceptAsync(id, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }
}