using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.User.Interfaces;

public interface IUserProfileService
{
    Task<Result<UserProfileDto>> GetUserProfileAsync(CancellationToken cancellationToken);
    Task<Result<UserProfileDto>> UpdateUserProfileAsync(UpdateUserProfileDto updateDto,CancellationToken cancellationToken);
    Task<Result<string>> ChangePasswordAsync(string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}