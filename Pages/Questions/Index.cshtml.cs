using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Pages.Questions;

public class QuestionsIndexModel : PageModel
{
    private readonly IQuestionService _qs;
    public QuestionsIndexModel(IQuestionService qs) { _qs = qs; }

    public List<Question> Questions { get; set; } = new();
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public string? Tag    { get; set; }

    public async Task OnGetAsync() => Questions = await _qs.GetAllAsync(Search, Tag);
}
