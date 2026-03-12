using QAWebApp.DTOs;
using QAWebApp.Models;

namespace QAWebApp.Services.Interfaces;

public interface IQuestionService
{
    Task<(bool Success, string Message, Question? Question)> CreateAsync(QuestionCreateDto dto, int userId);
    Task<(bool Success, string Message)> UpdateAsync(int id, QuestionUpdateDto dto, int userId);
    Task<(bool Success, string Message)> DeleteAsync(int id, int userId);
    Task<Question?> GetByIdAsync(int id);
    Task<List<Question>> GetAllAsync(string? search, string? tag);
    Task<List<Question>> GetLatestAsync(int count = 10);
    Task IncrementViewAsync(int id);
}
