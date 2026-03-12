using Microsoft.EntityFrameworkCore;
using QAWebApp.Data;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Services.Implementations;

public class TagService : ITagService
{
    private readonly ApplicationDbContext _db;
    public TagService(ApplicationDbContext db) { _db = db; }

    public async Task<List<Tag>> GetOrCreateTagsAsync(string tagsCsv)
    {
        var names = tagsCsv.Split(',')
            .Select(t => t.Trim().ToLower())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct().ToList();

        var result = new List<Tag>();
        foreach (var name in names)
        {
            var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == name)
                      ?? new Tag { Name = name, CreatedAt = DateTime.UtcNow };
            if (tag.Id == 0) { _db.Tags.Add(tag); await _db.SaveChangesAsync(); }
            result.Add(tag);
        }
        return result;
    }

    public async Task<List<Tag>> GetAllAsync()
        => await _db.Tags.Include(t => t.Questions).OrderBy(t => t.Name).ToListAsync();

    public async Task<List<Tag>> GetPopularAsync(int count = 10)
        => await _db.Tags.Include(t => t.Questions)
               .OrderByDescending(t => t.Questions.Count).Take(count).ToListAsync();
}