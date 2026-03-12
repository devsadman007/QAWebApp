using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController, Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionService _qs;
    public QuestionsController(IQuestionService qs) { _qs = qs; }
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost, Authorize]
    public async Task<IActionResult> Create([FromBody] QuestionCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _qs.CreateAsync(dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message, questionId = r.Question!.Id });
    }

    [HttpPut("{id}"), Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] QuestionUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _qs.UpdateAsync(id, dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }

    [HttpDelete("{id}"), Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _qs.DeleteAsync(id, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }
}