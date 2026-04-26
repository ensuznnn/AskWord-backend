using AskMeBackend.Domain.Entities;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface ICommentReadRepository : IReadRepository<Comment>
    {

        IQueryable<Comment> GetRepliesByParentId(Guid parentCommentId);
        IQueryable<Comment> GetRootCommentsWithPreview(Guid wordId);
        IQueryable<CommentLike> GetLikesByCommentId(Guid commentId);

    }
}
