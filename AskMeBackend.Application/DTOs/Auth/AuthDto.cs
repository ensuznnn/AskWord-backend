namespace AskMeBackend.Application.DTOs.Auth
{

    public record LoginRequestDto(string UserNameOrEmail, string Password);

    public record RefreshTokenRequestDto(string RefreshToken); 

    public record RevokeRefreshTokenRequestDto(string RefreshToken);

    public record LogoutRequestDto(string RefreshToken);

    public record CleanupExpiredTokensRequestDto(string UserId);

    public record LoginResponseDto(string AccessToken,string RefreshToken,DateTime AccessTokenExpiration,DateTime RefreshTokenExpiration);

    public record RefreshTokenResponseDto(string AccessToken,string RefreshToken,DateTime AccessTokenExpiration,DateTime RefreshTokenExpiration);

    public record LogoutResponseDto(bool Succeeded, string Message = "");

    public record RevokeRefreshTokenResponseDto(bool Succeeded, string Message = "");

    public record CleanupExpiredTokensResponseDto(bool Succeeded, string Message = "");



    public record RegisterUserRequestDto(string UserName, string Email, string Password);
    public record RegisterUserResponseDto(string Id, bool Succeeded, string Message = "");

    public record ResetPasswordRequest(string Email,string Token,string NewPassword);

    public record ForgotPasswordRequest(string Email);
}