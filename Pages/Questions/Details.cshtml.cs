using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Pages.Questions;

public class DetailsModel : PageModel
{
    private readonly IQuestionService _qs;
    public DetailsModel(IQuestionService qs) { _qs = qs; }

    public Question? Question { get; set; }

    public async Task<IActionResult> OnGetAsync([FromQuery] int id)
    {
        Question = await _qs.GetByIdAsync(id);
        if (Question != null) await _qs.IncrementViewAsync(id);
        return Page();
    }
}
