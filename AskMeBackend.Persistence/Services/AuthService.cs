using AskMeBackend.Application.Abstractions.Token;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Auth;
using AskMeBackend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Email;
using AskMeBackend.Infrastructure.Email;


public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly ITokenHandler _tokenHandler;
    private readonly ILogger<AuthService> _logger;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IUserContext _userContext;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IEmailQueue _emailQueue;
    
    private readonly int _accessTokenSeconds;
    private readonly int _refreshTokenSeconds;

    public AuthService(UserManager<AppUser> userManager,ITokenHandler tokenHandler,ILogger<AuthService> logger,IConfiguration configuration,IRefreshTokenService refreshTokenService,IHttpContextAccessor httpContextAccessor,IUserContext userContext,IUnitOfWork unitOfWork,IEmailService emailService,IEmailQueue emailQueue)
    {
        _userManager = userManager;
        _tokenHandler = tokenHandler;
        _logger = logger;
        _refreshTokenService = refreshTokenService;

        _accessTokenSeconds =
            int.TryParse(configuration["Token:AccessTokenSeconds"], out var aSec) ? aSec : 3600;

        _refreshTokenSeconds =
            int.TryParse(configuration["Token:RefreshTokenSeconds"], out var rSec) ? rSec : 86400;

        _httpContextAccessor = httpContextAccessor;
        _userContext = userContext;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _emailQueue = emailQueue;
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(string userNameOrEmail,string password,CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByNameAsync(userNameOrEmail)
                   ?? await _userManager.FindByEmailAsync(userNameOrEmail);

        if (user == null)
            return Result<LoginResponseDto>.Failure(
                Error.Unauthorized("Invalid credentials"));

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            await _userManager.AccessFailedAsync(user);
            _logger.LogWarning("Failed login attempt for user: {User}", userNameOrEmail);
            return Result<LoginResponseDto>.Failure(
                Error.Unauthorized("Invalid credentials"));
        }

        await _userManager.ResetAccessFailedCountAsync(user);

        var token = _tokenHandler.CreateAccessToken(_accessTokenSeconds, _refreshTokenSeconds, user);

        await _refreshTokenService.SaveRefreshTokenAsync(user.Id, token.RefreshToken, token.RefreshTokenExpiration, cancellationToken);

        _httpContextAccessor.HttpContext?.Response.Cookies.Append(
            "refreshToken",
            token.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = token.RefreshTokenExpiration
            });

        var response = new LoginResponseDto(
            token.AccessToken,
            token.RefreshToken,
            token.AccessTokenExpiration,
            token.RefreshTokenExpiration
        );

        return Result<LoginResponseDto>.Success(response, "Login successful");
    }

    public async Task<Result> LogoutAsync(CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
        {
            _logger.LogWarning("Unauthorized logout attempt: {Message}", userIdResult.Message);
            return Result.Failure(Error.Unauthorized(userIdResult.Message!));
        }

        var currentUserId = userIdResult.Value;

        var refreshTokenResult = _userContext.GetRefreshToken();
        if (!refreshTokenResult.IsSuccess)
            return Result.Success("Already logged out");

        var refreshToken = refreshTokenResult.Value;

        var tokenOwnerResult = await _refreshTokenService.GetUserIdByTokenAsync(refreshToken, cancellationToken);
        if (!tokenOwnerResult.IsSuccess || tokenOwnerResult.Value != currentUserId)
        {
            _logger.LogWarning("User {UserId} attempted logout with invalid token", currentUserId);
            return Result.Failure(Error.Unauthorized("Invalid Request"));
        }

        await _refreshTokenService.RevokeRefreshTokenAsync(refreshToken, currentUserId, cancellationToken);

        _httpContextAccessor.HttpContext?.Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/"
        });

        _logger.LogInformation("User {UserId} successfully logged out", currentUserId);
        return Result.Success("Logout successful");
    }

    public async Task<Result<RegisterUserResponseDto>> RegisterAsync(string userName,string email,string password,CancellationToken cancellationToken)
    {
        var newUser = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = userName,
            Email = email
        };
        var now = DateTime.UtcNow;
        var result = await _userManager.CreateAsync(newUser, password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => Error.BadRequest(e.Description)).ToList();
            return Result<RegisterUserResponseDto>.Failure(errors);
        }
        _logger.LogInformation("User created: {User}", newUser.UserName);

        var userProfile = new UserProfile
        {
            UserId = newUser.Id,
            FirstName = "",
            LastName = "",
            DateOfBirth = null,
            Gender = null,
            CreatedAt = now,
            UpdatedAt = now,
            Settings = new UserSettings
            {
                MainLanguage = "en",
                TimeZone = "UTC",
                CreatedAt = now,
                UpdatedAt = now,
                PreferredLanguages = new List<UserPreferredLanguage>
                {
                    new UserPreferredLanguage
                    {
                        Id = Guid.NewGuid(),
                        LanguageCode = "en", // varsayılan dil
                        CreatedAt = now,
                        UpdatedAt = now
                    }
                }
            }
        };

        await _unitOfWork.WriteRepository<UserProfile>().AddAsync(userProfile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new RegisterUserResponseDto(newUser.Id, true, "You can login to your account now");
        return Result<RegisterUserResponseDto>.Success(response, "User created");
    }

    public async Task<Result<string>> ForgotPasswordAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return Result<string>.Success("If the account exists, a reset link has been sent.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var resetUrl =
            $"http://localhost:5173/auth/reset-password?email={Uri.EscapeDataString(user.Email)}" +
            $"&token={Uri.EscapeDataString(token)}";

        var html = EmailTemplates.PasswordReset(user.UserName, resetUrl);

        _emailQueue.Enqueue(new EmailMessage
        {
            To = user.Email,
            Subject = "Password Reset",
            Body = html
        });

        return Result<string>.Success("If the account exists, a reset link has been sent.");
    }

    public async Task<Result<string>> ResetPasswordAsync(string email,string token,string newPassword,CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
            return Result<string>.Failure(Error.Validation("Invalid request"));

        var result = await _userManager.ResetPasswordAsync(
            user,
            token,
            newPassword
        );

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(x => x.Description));
            return Result<string>.Failure(Error.Validation(errors));
        }

        await _refreshTokenService.RevokeAllTokensAsync(user.Id, cancellationToken);

        return Result<string>.Success("Password reset successful");
    }
}