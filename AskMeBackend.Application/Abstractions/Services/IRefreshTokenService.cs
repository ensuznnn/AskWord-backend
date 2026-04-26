using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IRefreshTokenService
    {
        Task<Result<SaveRefreshTokenResponseDto>> SaveRefreshTokenAsync(string userId, string refreshToken, DateTime expiration, CancellationToken cancellationToken = default);
        Task<Result<RefreshTokenResponseDto>> RefreshTokenAsync(CancellationToken cancellationToken = default);
        Task<Result<RevokeRefreshTokenResponseDto>> RevokeRefreshTokenAsync(string userId, string refreshToken, CancellationToken cancellationToken = default);
        Task<Result<RevokeRefreshTokenResponseDto>> RevokeAllTokensAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result<CleanupExpiredTokensResponseDto>> CleanupExpiredTokensAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result<string>> GetUserIdByTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    }
}