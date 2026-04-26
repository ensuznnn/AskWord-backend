using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;


namespace AskMeBackend.Persistence.Repositories
{
    public class CommentStatsReadRepository : ReadRepository<CommentStats>, ICommentStatsReadRepository
    {
        public CommentStatsReadRepository(AppDbContext context) : base(context) { }

        public async Task<CommentStats> GetByCommentIdAsync(Guid commentId)
        {
            return await Table.FirstOrDefaultAsync(s => s.CommentId == commentId);
        }
    }

}
