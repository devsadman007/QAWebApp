using System.ComponentModel.DataAnnotations;

namespace QAWebApp.DTOs;

public class QuestionCreateDto
{
    [Required, StringLength(300, MinimumLength = 10)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(10000, MinimumLength = 20)]
    public string Body { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty; // comma-separated e.g. "csharp, aspnet"
}

public class QuestionUpdateDto
{
    [Required, StringLength(300, MinimumLength = 10)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(10000, MinimumLength = 20)]
    public string Body { get; set; } = string.Empty;

    public string Tags { get; set; } = string.Empty;
}

