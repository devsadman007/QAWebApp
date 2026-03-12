using System.ComponentModel.DataAnnotations;

namespace QAWebApp.Models;

public class Vote
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int Type { get; set; }  // 1 = upvote, -1 = downvote

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public int? QuestionId { get; set; }
    public Question? Question { get; set; }

    public int? AnswerId { get; set; }
    public Answer? Answer { get; set; }
}