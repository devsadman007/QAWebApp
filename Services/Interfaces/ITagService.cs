using QAWebApp.Models;

namespace QAWebApp.Services.Interfaces;

public interface ITagService
{
    Task<List<Tag>> GetOrCreateTagsAsync(string tagsCsv);
    Task<List<Tag>> GetAllAsync();
    Task<List<Tag>> GetPopularAsync(int count = 10);
}
