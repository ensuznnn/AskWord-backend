using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AskMeBackend.Persistence.Repositories
{
    public class CommentReadRepository : ReadRepository<Comment>, ICommentReadRepository
    {
        public CommentReadRepository(AppDbContext context) : base(context)
        {
        }

        public IQueryable<Comment> GetRepliesByParentId(Guid parentCommentId)
        {
            return Table
                .Include(c => c.User)
                .Include(c=> c.CommentStats)
                .Where(c => c.ParentCommentId == parentCommentId)
                .OrderBy(c => c.CreatedAt);
        }
    
        public IQueryable<Comment> GetRootCommentsWithPreview(Guid wordId)
        {
            return Table
                .Where(c => c.WordId == wordId && c.ParentCommentId == null)
                .OrderByDescending(c => c.CreatedAt);
        }

        public IQueryable<CommentLike> GetLikesByCommentId(Guid commentId)
        {
            return _context.Set<CommentLike>()
                .Where(l => l.CommentId == commentId)
                .Include(l => l.User);
        }


    }
}
