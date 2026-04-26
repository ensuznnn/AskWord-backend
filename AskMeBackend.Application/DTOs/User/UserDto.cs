namespace AskMeBackend.Application.DTOs.User
{
    public record UserDto(string Id, string Email, string UserName);

    public record CreateUserRequestDto(string UserName, string Email, string Password);
    public record CreateUserResponseDto(string Id, bool Succeeded, string Message = "");

    public record UpdatePasswordRequestDto(string UserName, string NewPassword, string ResetToken);
    public record UpdatePasswordResponseDto(bool Succeeded, string Message = "");


    public record SaveRefreshTokenRequestDto(string UserId, string RefreshToken, DateTime Expiration);
    public record SaveRefreshTokenResponseDto(bool Succeeded, string Message = "");

    public record UpdateRefreshTokenRequestDto(string RefreshToken, DateTime AccessTokenDate, int AddOnAccessTokenDate,string UserId);
    public record UpdateRefreshTokenResponseDto(bool Succeeded, string Message = "");

    public record RevokeRefreshTokenRequestDto(string RefreshToken,string UserId);
    public record RevokeRefreshTokenResponseDto(bool Succeeded, string Message = "");

    public record CleanupExpiredTokensRequestDto(string UserId);
    public record CleanupExpiredTokensResponseDto(bool Succeeded, string Message = "");


    public record LoginRequestDto(string UserNameOrEmail, string Password);
    public record LoginResponseDto(string AccessToken,string RefreshToken,DateTime AccessTokenExpiration,DateTime RefreshTokenExpiration);

    public record RefreshTokenRequestDto(string RefreshToken,string UserId);
    public record RefreshTokenResponseDto(string AccessToken,string RefreshToken,DateTime AccessTokenExpiration, DateTime RefreshTokenExpiration);


    public record UserSettingsDto(string MainLanguage,string TimeZone,List<string> PreferredLanguages);
    public record UserProfileDto(string UserId,string FirstName,string LastName,DateTime? DateOfBirth,string? Gender,UserSettingsDto Settings);
    public record UpdateUserProfileDto(string? FirstName = null,string? LastName = null,DateTime? DateOfBirth = null,string? Gender = null,string? MainLanguage = null,string? TimeZone = null,List<string>? PreferredLanguages = null);
}