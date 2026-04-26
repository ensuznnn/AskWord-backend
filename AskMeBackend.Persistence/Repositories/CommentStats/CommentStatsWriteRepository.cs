using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;


namespace AskMeBackend.Persistence.Repositories
{
    public class CommentStatsWriteRepository : WriteRepository<CommentStats>, ICommentStatsWriteRepository
    {
        public CommentStatsWriteRepository(AppDbContext context) : base(context) { }
    }
}
