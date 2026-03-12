using Microsoft.AspNetCore.Mvc.RazorPages;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Pages;

public class IndexModel : PageModel
{
    private readonly IQuestionService _qs;
    private readonly ITagService      _ts;
    public IndexModel(IQuestionService qs, ITagService ts) { _qs = qs; _ts = ts; }

    public List<Question> Questions   { get; set; } = new();
    public List<Tag>      PopularTags { get; set; } = new();

    public async Task OnGetAsync()
    {
        Questions   = await _qs.GetLatestAsync(10);
        PopularTags = await _ts.GetPopularAsync(10);
    }
}
