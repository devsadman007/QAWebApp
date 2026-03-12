using System.ComponentModel.DataAnnotations;
using QAWebApp.Models;

namespace QAWebApp.DTOs;

public class VoteDto
{
    [Required] public int Type { get; set; }  // 1 = up, -1 = down
    public int? QuestionId { get; set; }
    public int? AnswerId { get; set; }
}
