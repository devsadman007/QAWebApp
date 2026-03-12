using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAWebApp.DTOs;
using QAWebApp.Services.Interfaces;
using System.Security.Claims;

namespace QAWebApp.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _cs;
    public CommentsController(ICommentService cs) { _cs = cs; }
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CommentCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _cs.CreateAsync(dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new
        {
            commentId = r.Comment!.Id,
            body = r.Comment.Body,
            username = r.Comment.User?.Username,
            userId = r.Comment.UserId,
            createdAt = r.Comment.CreatedAt.ToString("MMM dd")
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CommentUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = await _cs.UpdateAsync(id, dto, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _cs.DeleteAsync(id, UserId);
        if (!r.Success) return BadRequest(new { message = r.Message });
        return Ok(new { message = r.Message });
    }
}