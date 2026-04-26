using AskMeBackend.Application.Common;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Auth;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(string userNameOrEmail,string password,CancellationToken cancellationToken);
        Task<Result> LogoutAsync(CancellationToken cancellationToken);
        Task<Result<RegisterUserResponseDto>> RegisterAsync(string userName,string email,string password,CancellationToken cancellation);
        Task<Result<string>> ForgotPasswordAsync(string email, CancellationToken cancellationToken = default);
        Task<Result<string>> ResetPasswordAsync(string email,string token, string newPassword,CancellationToken cancellationToken = default);
    }
}