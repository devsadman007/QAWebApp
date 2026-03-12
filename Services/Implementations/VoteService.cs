using Microsoft.EntityFrameworkCore;
using QAWebApp.Data;
using QAWebApp.DTOs;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Services.Implementations;

public class VoteService : IVoteService
{
    private readonly ApplicationDbContext _db;
    public VoteService(ApplicationDbContext db) { _db = db; }

    public async Task<(bool Success, string Message)> VoteAsync(VoteDto dto, int userId)
    {
        if (dto.QuestionId == null && dto.AnswerId == null)
            return (false, "Must vote on a question or answer");

        var existing = await _db.Votes.FirstOrDefaultAsync(v =>
            v.UserId == userId && v.QuestionId == dto.QuestionId && v.AnswerId == dto.AnswerId);

        if (existing != null)
        {
            // Toggle off if same vote
            if (existing.Type == dto.Type)
            {
                await ChangeCount(dto, -existing.Type);
                _db.Votes.Remove(existing);
                await _db.SaveChangesAsync();
                return (true, "Vote removed");
            }
            // Change vote direction
            await ChangeCount(dto, dto.Type - existing.Type);
            existing.Type = dto.Type;
            await _db.SaveChangesAsync();
            return (true, "Vote changed");
        }

        _db.Votes.Add(new Vote { Type = dto.Type, UserId = userId, QuestionId = dto.QuestionId, AnswerId = dto.AnswerId });
        await ChangeCount(dto, dto.Type);
        await _db.SaveChangesAsync();
        return (true, "Vote recorded");
    }

    private async Task ChangeCount(VoteDto dto, int delta)
    {
        if (dto.QuestionId.HasValue)
        {
            var q = await _db.Questions.FindAsync(dto.QuestionId.Value);
            if (q != null) q.VoteCount += delta;
        }
        if (dto.AnswerId.HasValue)
        {
            var a = await _db.Answers.FindAsync(dto.AnswerId.Value);
            if (a != null) a.VoteCount += delta;
        }
    }
}