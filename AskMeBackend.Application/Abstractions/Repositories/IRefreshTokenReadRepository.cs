using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;

public interface IRefreshTokenReadRepository : IReadRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetByUserIdAsync(string userId);
}