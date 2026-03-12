using Microsoft.AspNetCore.Mvc.RazorPages;
using QAWebApp.Models;
using QAWebApp.Services.Interfaces;

namespace QAWebApp.Pages.Tags;

public class TagsIndexModel : PageModel
{
    private readonly ITagService _ts;
    public TagsIndexModel(ITagService ts) { _ts = ts; }

    public List<Tag> Tags { get; set; } = new();
    public async Task OnGetAsync() => Tags = await _ts.GetAllAsync();
}
