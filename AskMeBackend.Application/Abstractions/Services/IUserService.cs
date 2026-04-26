using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IUserService
    {
        Task<Result<CreateUserResponseDto>> CreateUserAsync(string userName, string email, string password);
        Task<Result<PagedResult<UserDto>>> GetAllUsersAsync(int? page, int? size);
        Task<Result<UserDto>> GetUserByEmailAsync(string email);
        Task<Result<UserDto>> GetUserByIdAsync(string id);
        Task<Result<UserDto>> GetUserByUsernameAsync(string userName);
        Task<Result<UserDto>> GetCurrentUserAsync();

        Task<Result<UpdatePasswordResponseDto>> UpdatePasswordAsync(string userName, string resetToken, string newPassword);
        Task<Result<UserDto>> ValidateUserAsync(string userNameOrEmail, string password);
    }
}