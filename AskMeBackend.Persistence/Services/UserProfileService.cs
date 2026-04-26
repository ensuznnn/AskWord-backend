using AskMeBackend.Application.User.Interfaces;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AskMeBackend.Application.DTOs.User;
using Microsoft.AspNetCore.Identity;


namespace AskMeBackend.Persistence.Services;

public class UserProfileService : IUserProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;
    private readonly UserManager<AppUser> _userManager;
    private readonly IRefreshTokenService _refreshTokenService;

    public UserProfileService(IUnitOfWork unitOfWork, IUserContext userContext, UserManager<AppUser> userManager, IRefreshTokenService refreshTokenService)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
        _userManager = userManager;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Result<UserProfileDto>> GetUserProfileAsync(CancellationToken cancellation)
    {

        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<UserProfileDto>.Failure(Error.Unauthorized(userIdResult.Message!));

        var userId = userIdResult.Value;

        var profile = await _unitOfWork.ReadRepository<UserProfile>()
            .GetAll()
            .Include(p => p.Settings)
                .ThenInclude(s => s.PreferredLanguages)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellation);

        if (profile == null)
            return Result<UserProfileDto>.Failure(Error.NotFound("User profile not found."));

        var dto = new UserProfileDto(
            UserId: profile.UserId,
            FirstName: profile.FirstName,
            LastName: profile.LastName,
            DateOfBirth: profile.DateOfBirth,
            Gender: profile.Gender,
            Settings: new UserSettingsDto(
                MainLanguage: profile.Settings?.MainLanguage ?? "en",
                TimeZone: profile.Settings?.TimeZone ?? "UTC",
                PreferredLanguages: profile.Settings?.PreferredLanguages
                                    .Select(pl => pl.LanguageCode)
                                    .ToList() ?? new List<string>()
            )
        );

        return Result<UserProfileDto>.Success(dto);
    }

    public async Task<Result<UserProfileDto>> UpdateUserProfileAsync(UpdateUserProfileDto updateDto, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<UserProfileDto>.Failure(Error.Unauthorized(userIdResult.Message!));

        var userId = userIdResult.Value;

        var profile = await _unitOfWork.ReadRepository<UserProfile>()
            .GetAll()
            .Include(p => p.Settings)
                .ThenInclude(s => s.PreferredLanguages)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile == null)
            return Result<UserProfileDto>.Failure(Error.NotFound("User profile not found."));


        if (!string.IsNullOrEmpty(updateDto.FirstName)) profile.FirstName = updateDto.FirstName;
        if (!string.IsNullOrEmpty(updateDto.LastName)) profile.LastName = updateDto.LastName;
        if (updateDto.DateOfBirth.HasValue)
            profile.DateOfBirth = DateTime.SpecifyKind(updateDto.DateOfBirth.Value, DateTimeKind.Utc);
        if (!string.IsNullOrEmpty(updateDto.Gender)) profile.Gender = updateDto.Gender;

        if (profile.Settings == null)
        {
            profile.Settings = new UserSettings
            {
                Id = Guid.NewGuid(),
                UserProfileId = profile.Id,
                MainLanguage = updateDto.MainLanguage ?? "en",
                TimeZone = updateDto.TimeZone ?? "UTC",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.WriteRepository<UserSettings>().AddAsync(profile.Settings);
        }
        else
        {
            if (!string.IsNullOrEmpty(updateDto.MainLanguage)) profile.Settings.MainLanguage = updateDto.MainLanguage;
            if (!string.IsNullOrEmpty(updateDto.TimeZone)) profile.Settings.TimeZone = updateDto.TimeZone;
            profile.Settings.UpdatedAt = DateTime.UtcNow;
        }

        if (updateDto.PreferredLanguages != null)
        {
            foreach (var lang in profile.Settings.PreferredLanguages.ToList())
            {
                _unitOfWork.WriteRepository<UserPreferredLanguage>().Delete(lang);
            }
            foreach (var langCode in updateDto.PreferredLanguages.Distinct())
            {
                var newLang = new UserPreferredLanguage
                {
                    Id = Guid.NewGuid(),
                    LanguageCode = langCode,
                    UserSettingsId = profile.Settings.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _unitOfWork.WriteRepository<UserPreferredLanguage>().AddAsync(newLang);
            }
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new UserProfileDto(
            UserId: profile.UserId,
            FirstName: profile.FirstName,
            LastName: profile.LastName,
            DateOfBirth: profile.DateOfBirth,
            Gender: profile.Gender,
            Settings: new UserSettingsDto(
                MainLanguage: profile.Settings.MainLanguage,
                TimeZone: profile.Settings.TimeZone,
                PreferredLanguages: profile.Settings.PreferredLanguages.Select(pl => pl.LanguageCode).ToList()
            )
        );

        return Result<UserProfileDto>.Success(dto, "Profile updated successfully.");
    }

    public async Task<Result<string>> ChangePasswordAsync(string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<string>.Failure(Error.Unauthorized(userIdResult.Message!));

        var userId = userIdResult.Value;

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Result<string>.Failure(Error.NotFound("User not found"));

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result<string>.Failure(Error.Validation($"Password change failed: {errors}"));
        }
        await _refreshTokenService.RevokeAllTokensAsync(userId, cancellationToken);

        return Result<string>.Success("Password changed successfully. All active sessions have been logged out.");
    }


}