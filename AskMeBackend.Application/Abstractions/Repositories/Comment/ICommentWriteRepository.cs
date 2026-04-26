using AskMeBackend.Domain.Entities;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface ICommentWriteRepository : IWriteRepository<Comment>
    {
        Task<bool> LikeCommentAsync(Guid commentId, string userId, CancellationToken cancellationToken);
        
    }
}
