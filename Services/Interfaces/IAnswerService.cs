using QAWebApp.DTOs;
using QAWebApp.Models;

namespace QAWebApp.Services.Interfaces;

public interface IAnswerService
{
    Task<(bool Success, string Message, Answer? Answer)> CreateAsync(AnswerCreateDto dto, int userId);
    Task<(bool Success, string Message)> UpdateAsync(int id, AnswerUpdateDto dto, int userId);
    Task<(bool Success, string Message)> DeleteAsync(int id, int userId);
    Task<(bool Success, string Message)> AcceptAsync(int answerId, int questionOwnerId);
}
