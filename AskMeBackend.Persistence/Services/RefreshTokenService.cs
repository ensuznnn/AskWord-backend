using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.Token;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AskMeBackend.Persistence.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenHandler _tokenHandler;
        private readonly ILogger<RefreshTokenService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserContext _userContext;

        private readonly int _accessTokenSeconds;
        private readonly int _refreshTokenSeconds;

        public RefreshTokenService(
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            ITokenHandler tokenHandler,
            ILogger<RefreshTokenService> logger,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _tokenHandler = tokenHandler;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _userContext = userContext;

            _accessTokenSeconds = int.TryParse(configuration["Token:AccessTokenSeconds"], out var aSec) ? aSec : 900;
            _refreshTokenSeconds = int.TryParse(configuration["Token:RefreshTokenSeconds"], out var rSec) ? rSec : 604800;
        }

        #region Helpers

        private string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(token);
            return Convert.ToBase64String(sha256.ComputeHash(bytes));
        }

        private string GetDeviceInfo()
        {
            var ctx = _httpContextAccessor.HttpContext;
            var ua = ctx?.Request.Headers["User-Agent"].ToString() ?? "Unknown";
            var ip = ctx?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var deviceId = ctx?.Request.Cookies["DeviceId"] ?? Guid.NewGuid().ToString();
            return $"{deviceId} | {ua} | IP:{ip}";
        }

        private string GetIp() =>
            _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        private async Task<RefreshToken?> GetTokenAsync(string refreshToken, CancellationToken ct)
        {
            var hashed = HashToken(refreshToken);

            return await _unitOfWork.ReadRepository<RefreshToken>()
                .GetSingleAsync(
                    x => x.Token == hashed,
                    tracking: true,
                    cancellationToken: ct);
        }

        #endregion

        #region Save Token

        public async Task<Result<SaveRefreshTokenResponseDto>> SaveRefreshTokenAsync(
            string userId,
            string refreshToken,
            DateTime expiration,
            CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<SaveRefreshTokenResponseDto>.Failure(Error.NotFound("User not found"));

            var entity = new RefreshToken
            {
                Token = HashToken(refreshToken),
                UserId = userId,
                Expiration = expiration,
                DeviceInfo = GetDeviceInfo(),
                IsRevoked = false,
                IsUsed = false
            };

            await _unitOfWork.WriteRepository<RefreshToken>().AddAsync(entity);

            await _unitOfWork.WriteRepository<RefreshTokenAudit>().AddAsync(new RefreshTokenAudit
            {
                UserId = userId,
                Action = "Created",
                TokenHash = entity.Token,
                DeviceInfo = entity.DeviceInfo,
                IpAddress = GetIp(),
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync(ct);

            return Result<SaveRefreshTokenResponseDto>.Success(
                new SaveRefreshTokenResponseDto(true, "Saved"));
        }

        #endregion

        #region Refresh Token (FINAL SAFE VERSION)

        public async Task<Result<RefreshTokenResponseDto>> RefreshTokenAsync(
    CancellationToken ct = default)
        {
            var tokenResult = _userContext.GetRefreshToken();

            if (!tokenResult.IsSuccess)
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("No refresh token"));

            var rawToken = tokenResult.Value;

            if (string.IsNullOrWhiteSpace(rawToken))
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Invalid token"));

            var hashed = HashToken(rawToken);

 
            var existing = await _unitOfWork.ReadRepository<RefreshToken>()
                .GetSingleAsync(x => x.Token == hashed, tracking: true, cancellationToken: ct);

            if (existing is null)
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Invalid token"));

            if (existing.Expiration <= DateTime.UtcNow)
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Expired token"));

            if (existing.IsUsed)
            {
                await this.RevokeAllTokensAsync(existing.UserId, ct);

                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Token reuse detected"));
            }
            if (existing.IsRevoked)
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Token revoked"));

            var currentUserIdResult = _userContext.GetUserId();

            if (currentUserIdResult.IsSuccess &&
                !string.IsNullOrEmpty(currentUserIdResult.Value) &&
                currentUserIdResult.Value != existing.UserId)
            {
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.Unauthorized("Token does not belong to user"));
            }

            var currentDevice = GetDeviceInfo();

           
            existing.IsUsed = true;
            existing.IsRevoked = true;
            existing.RevokedAt = DateTime.UtcNow;

            _unitOfWork.WriteRepository<RefreshToken>().Update(existing);

            var user = await _userManager.FindByIdAsync(existing.UserId);

            if (user is null)
                return Result<RefreshTokenResponseDto>.Failure(
                    Error.NotFound("User not found"));

            var newToken = _tokenHandler.CreateAccessToken(
                _accessTokenSeconds,
                _refreshTokenSeconds,
                user);

            var newHashed = HashToken(newToken.RefreshToken);

            var newEntity = new RefreshToken
            {
                Token = newHashed,
                UserId = user.Id,
                Expiration = newToken.RefreshTokenExpiration,
                DeviceInfo = currentDevice,
                IsRevoked = false,
                IsUsed = false
            };

            await _unitOfWork.WriteRepository<RefreshToken>().AddAsync(newEntity);

            await _unitOfWork.WriteRepository<RefreshTokenAudit>().AddAsync(
                new RefreshTokenAudit
                {
                    UserId = user.Id,
                    Action = "Rotated",
                    TokenHash = newHashed,
                    DeviceInfo = currentDevice,
                    IpAddress = GetIp(),
                    Timestamp = DateTime.UtcNow
                });

            await _unitOfWork.SaveChangesAsync(ct);

            var ctx = _httpContextAccessor.HttpContext;

            ctx?.Response.Cookies.Delete("refreshToken");

            ctx?.Response.Cookies.Append("refreshToken", newToken.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = newToken.RefreshTokenExpiration,
                Path = "/"
            });

            return Result<RefreshTokenResponseDto>.Success(
                new RefreshTokenResponseDto(
                    newToken.AccessToken,
                    newToken.RefreshToken,
                    newToken.AccessTokenExpiration,
                    newToken.RefreshTokenExpiration));
        }

        #endregion

        #region Revoke

        public async Task<Result<RevokeRefreshTokenResponseDto>> RevokeRefreshTokenAsync(
            string userId,
            string refreshToken,
            CancellationToken ct = default)
        {
            var token = await GetTokenAsync(refreshToken, ct);

            if (token is null)
                return Result<RevokeRefreshTokenResponseDto>.Failure(Error.NotFound("Token not found"));

            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;

            _unitOfWork.WriteRepository<RefreshToken>().Update(token);

            await _unitOfWork.WriteRepository<RefreshTokenAudit>().AddAsync(new RefreshTokenAudit
            {
                UserId = userId,
                Action = "Revoked",
                TokenHash = token.Token,
                DeviceInfo = token.DeviceInfo,
                IpAddress = GetIp(),
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync(ct);

            return Result<RevokeRefreshTokenResponseDto>.Success(
                new RevokeRefreshTokenResponseDto(true, "Revoked"));
        }

        public async Task<Result<RevokeRefreshTokenResponseDto>> RevokeAllTokensAsync(
            string userId,
            CancellationToken ct = default)
        {
            var count = await _unitOfWork.WriteRepository<RefreshToken>()
                .UpdateWhereAsync(
                    x => x.UserId == userId && !x.IsRevoked,
                    x =>
                    {
                        x.IsRevoked = true;
                        x.RevokedAt = DateTime.UtcNow;
                    });

            await _unitOfWork.WriteRepository<RefreshTokenAudit>().AddAsync(new RefreshTokenAudit
            {
                UserId = userId,
                Action = "RevokedAll",
                TokenHash = "",
                DeviceInfo = "",
                IpAddress = GetIp(),
                Timestamp = DateTime.UtcNow
            });

            await _unitOfWork.SaveChangesAsync(ct);

            return Result<RevokeRefreshTokenResponseDto>.Success(
                new RevokeRefreshTokenResponseDto(true, $"{count} tokens revoked"));
        }

        public async Task<Result<RevokeRefreshTokenResponseDto>> RevokeAllTokensAsync(
            CancellationToken ct = default)
        {
            var userId = _userContext.GetUserId();

            if (!userId.IsSuccess)
                return Result<RevokeRefreshTokenResponseDto>.Failure(
                    Error.Unauthorized(userId.Message!));

            return await RevokeAllTokensAsync(userId.Value, ct);
        }

        #endregion

        #region Other Methods (UNCHANGED BUT SAFE)

        public async Task<Result<string>> GetUserIdByTokenAsync(
            string refreshToken,
            CancellationToken ct = default)
        {
            var hashed = HashToken(refreshToken);

            var token = await _unitOfWork.ReadRepository<RefreshToken>()
                .GetWhere(x => x.Token == hashed)
                .FirstOrDefaultAsync(ct);

            if (token is null)
                return Result<string>.Failure(Error.NotFound("Token not found"));

            return Result<string>.Success(token.UserId);
        }

        public Task<Result<CleanupExpiredTokensResponseDto>> CleanupExpiredTokensAsync(
            string userId,
            CancellationToken ct = default)
        {
            return ExecuteSafeAsync(async c =>
            {
                var count = await _unitOfWork.WriteRepository<RefreshToken>()
                    .DeleteWhereAsync(x => x.UserId == userId &&
                                           (x.IsRevoked || x.Expiration < DateTime.UtcNow));

                return Result<CleanupExpiredTokensResponseDto>.Success(
                    new CleanupExpiredTokensResponseDto(true, $"{count} deleted"));
            }, $"cleanup:{userId}", ct);
        }

        private Task<Result<T>> ExecuteSafeAsync<T>(
            Func<CancellationToken, Task<Result<T>>> action,
            string log,
            CancellationToken ct)
        {
            try
            {
                return action(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Log}", log);
                return Task.FromResult(Result<T>.Failure(Error.Internal("Error")));
            }
        }

        #endregion
    }
}