using Microsoft.EntityFrameworkCore;
using QAWebApp.Data;
using QAWebApp.DTOs;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Services.Implementations;

public class QuestionService : IQuestionService
{
    private readonly ApplicationDbContext _db;
    private readonly ITagService _tagService;
    public QuestionService(ApplicationDbContext db, ITagService tagService)
    { _db = db; _tagService = tagService; }

    public async Task<(bool Success, string Message, Question? Question)> CreateAsync(QuestionCreateDto dto, int userId)
    {
        var tags = await _tagService.GetOrCreateTagsAsync(dto.Tags);
        var q = new Question
        {
            Title = dto.Title,
            Body = dto.Body,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
        foreach (var t in tags) q.Tags.Add(t);
        _db.Questions.Add(q);
        await _db.SaveChangesAsync();
        return (true, "Question posted!", q);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(int id, QuestionUpdateDto dto, int userId)
    {
        var q = await _db.Questions.Include(x => x.Tags).FirstOrDefaultAsync(x => x.Id == id);
        if (q == null) return (false, "Question not found");
        if (q.UserId != userId) return (false, "You can only edit your own questions");

        q.Title = dto.Title;
        q.Body = dto.Body;
        q.UpdatedAt = DateTime.UtcNow;
        q.Tags.Clear();
        var tags = await _tagService.GetOrCreateTagsAsync(dto.Tags);
        foreach (var t in tags) q.Tags.Add(t);
        await _db.SaveChangesAsync();
        return (true, "Question updated");
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id, int userId)
    {
        var q = await _db.Questions.FindAsync(id);
        if (q == null) return (false, "Question not found");
        if (q.UserId != userId) return (false, "You can only delete your own questions");
        _db.Questions.Remove(q);
        await _db.SaveChangesAsync();
        return (true, "Question deleted");
    }

    public async Task<Question?> GetByIdAsync(int id)
        => await _db.Questions
            .Include(q => q.User)
            .Include(q => q.Tags)
            .Include(q => q.Comments.OrderBy(c => c.CreatedAt)).ThenInclude(c => c.User)
            .Include(q => q.Answers.OrderByDescending(a => a.IsAccepted).ThenByDescending(a => a.VoteCount))
                .ThenInclude(a => a.User)
            .Include(q => q.Answers).ThenInclude(a => a.Comments.OrderBy(c => c.CreatedAt))
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task<List<Question>> GetAllAsync(string? search, string? tag)
    {
        var q = _db.Questions.Include(x => x.User).Include(x => x.Tags)
                             .Include(x => x.Answers).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.Title.Contains(search) || x.Body.Contains(search));
        if (!string.IsNullOrWhiteSpace(tag))
            q = q.Where(x => x.Tags.Any(t => t.Name == tag.ToLower()));
        return await q.OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    public async Task<List<Question>> GetLatestAsync(int count = 10)
        => await _db.Questions.Include(q => q.User).Include(q => q.Tags)
               .Include(q => q.Answers).OrderByDescending(q => q.CreatedAt).Take(count).ToListAsync();

    public async Task IncrementViewAsync(int id)
    {
        var q = await _db.Questions.FindAsync(id);
        if (q == null) return;
        q.ViewCount++;
        await _db.SaveChangesAsync();
    }
}