using QAWebApp.DTOs;

namespace QAWebApp.Services.Interfaces;

public interface IVoteService
{
    Task<(bool Success, string Message)> VoteAsync(VoteDto dto, int userId);
}
