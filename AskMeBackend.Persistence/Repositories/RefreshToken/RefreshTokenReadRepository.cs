using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;

using Microsoft.EntityFrameworkCore;

namespace AskMeBackend.Persistence.Repositories
{
    public class RefreshTokenReadRepository : ReadRepository<RefreshToken>, IRefreshTokenReadRepository
    {
        public RefreshTokenReadRepository(AppDbContext context) : base(context) { }

        public async Task<RefreshToken?> GetByTokenAsync(string token) =>
            await Table.FirstOrDefaultAsync(x => x.Token == token);

        public async Task<List<RefreshToken>> GetByUserIdAsync(string userId) =>
            await Table.Where(x => x.UserId == userId).ToListAsync();
    }
}