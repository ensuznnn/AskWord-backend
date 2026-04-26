using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;

namespace AskMeBackend.Persistence.Repositories
{
    public class RefreshTokenWriteRepository : WriteRepository<RefreshToken>, IRefreshTokenWriteRepository
    {
        public RefreshTokenWriteRepository(AppDbContext context) : base(context) { }
    }
}