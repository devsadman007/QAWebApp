using QAWebApp.DTOs;
using QAWebApp.Models;

namespace QAWebApp.Services.Interfaces;

public interface IUserService
{
    Task<(bool Success, string Message, ApplicationUser? User)> RegisterAsync(RegisterDto dto);
    Task<(bool Success, string Message, ApplicationUser? User)> LoginAsync(LoginDto dto);
}
