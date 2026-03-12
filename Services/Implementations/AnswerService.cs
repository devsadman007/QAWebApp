using Microsoft.EntityFrameworkCore;
using QAWebApp.Data;
using QAWebApp.DTOs;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Services.Implementations;

public class AnswerService : IAnswerService
{
    private readonly ApplicationDbContext _db;
    public AnswerService(ApplicationDbContext db) { _db = db; }

    public async Task<(bool Success, string Message, Answer? Answer)> CreateAsync(AnswerCreateDto dto, int userId)
    {
        if (!await _db.Questions.AnyAsync(q => q.Id == dto.QuestionId))
            return (false, "Question not found", null);

        var a = new Answer { Body = dto.Body, QuestionId = dto.QuestionId, UserId = userId, CreatedAt = DateTime.UtcNow };
        _db.Answers.Add(a);
        await _db.SaveChangesAsync();
        return (true, "Answer posted!", a);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, AnswerUpdateDto dto, int userId)
    {
        var a = await _db.Answers.FindAsync(id);
        if (a == null) return (false, "Answer not found");
        if (a.UserId != userId) return (false, "You can only edit your own answers");
        a.Body = dto.Body; a.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, "Answer updated");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id, int userId)
    {
        var a = await _db.Answers.FindAsync(id);
        if (a == null) return (false, "Answer not found");
        if (a.UserId != userId) return (false, "You can only delete your own answers");
        _db.Answers.Remove(a);
        await _db.SaveChangesAsync();
        return (true, "Answer deleted");
    }

    public async Task<(bool Success, string Message)> AcceptAsync(int answerId, int questionOwnerId)
    {
        var a = await _db.Answers.Include(x => x.Question).FirstOrDefaultAsync(x => x.Id == answerId);
        if (a == null) return (false, "Answer not found");
        if (a.Question.UserId != questionOwnerId) return (false, "Only the question author can accept answers");

        // Remove acceptance from all other answers
        var others = await _db.Answers.Where(x => x.QuestionId == a.QuestionId).ToListAsync();
        foreach (var o in others) o.IsAccepted = false;

        a.IsAccepted = true;
        await _db.SaveChangesAsync();
        return (true, "Answer accepted");
    }
}