using QAWebApp.DTOs;
using QAWebApp.Models;

namespace QAWebApp.Services.Interfaces;

public interface ICommentService
{
    Task<(bool Success, string Message, Comment? Comment)> CreateAsync(CommentCreateDto dto, int userId);
    Task<(bool Success, string Message)> UpdateAsync(int id, CommentUpdateDto dto, int userId);
    Task<(bool Success, string Message)> DeleteAsync(int id, int userId);
}
