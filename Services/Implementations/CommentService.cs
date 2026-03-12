using Microsoft.EntityFrameworkCore;
using QAWebApp.Data;
using QAWebApp.DTOs;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Services.Implementations;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _db;
    public CommentService(ApplicationDbContext db) { _db = db; }

    public async Task<(bool Success, string Message, Comment? Comment)> CreateAsync(CommentCreateDto dto, int userId)
    {
        if (dto.QuestionId == null && dto.AnswerId == null)
            return (false, "Must belong to a question or answer", null);

        var c = new Comment { Body = dto.Body, UserId = userId, QuestionId = dto.QuestionId, AnswerId = dto.AnswerId, CreatedAt = DateTime.UtcNow };
        _db.Comments.Add(c);
        await _db.SaveChangesAsync();
        var saved = await _db.Comments.Include(x => x.User).FirstAsync(x => x.Id == c.Id);
        return (true, "Comment posted", saved);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, CommentUpdateDto dto, int userId)
    {
        var c = await _db.Comments.FindAsync(id);
        if (c == null) return (false, "Comment not found");
        if (c.UserId != userId) return (false, "You can only edit your own comments");
        c.Body = dto.Body; c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, "Comment updated");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id, int userId)
    {
        var c = await _db.Comments.FindAsync(id);
        if (c == null) return (false, "Comment not found");
        if (c.UserId != userId) return (false, "You can only delete your own comments");
        _db.Comments.Remove(c);
        await _db.SaveChangesAsync();
        return (true, "Comment deleted");
    }
}