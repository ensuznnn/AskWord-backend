using AskMeBackend.Domain.Entities;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface ICommentStatsReadRepository : IReadRepository<CommentStats>
    {
        Task<CommentStats> GetByCommentIdAsync(Guid commentId);
    }
}
