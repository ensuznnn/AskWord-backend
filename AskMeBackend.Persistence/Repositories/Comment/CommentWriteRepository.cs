using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AskMeBackend.Persistence.Repositories
{
    public class CommentWriteRepository : WriteRepository<Comment>, ICommentWriteRepository
    {
        public CommentWriteRepository(AppDbContext context) : base(context)
        {              
        }
       
   
        public async Task<bool> LikeCommentAsync(Guid commentId,string userId,CancellationToken cancellationToken)
        {
            var like = await _context.Set<CommentLike>()
                .FirstOrDefaultAsync(l => l.CommentId == commentId && l.UserId == userId);

            var stats = await _context.Set<CommentStats>()
                .FirstOrDefaultAsync(s => s.CommentId == commentId);

            if(like != null)
            {
                _context.Set<CommentLike>().Remove(like);

                if (stats != null && stats.LikeCount > 0)
                    stats.LikeCount--;
                await _context.SaveChangesAsync();
                return false;
            }
            else
            {
                await _context.Set<CommentLike>().AddAsync(new CommentLike 
                { 
                    CommentId = commentId,
                    UserId = userId 
                });
                if (stats != null)
                    stats.LikeCount++;
                else
                    await _context.Set<CommentStats>().AddAsync(new CommentStats
                    {
                        CommentId = commentId,
                        LikeCount = 1,
                        ReplyCount =0
                    });
                await _context.SaveChangesAsync();
                return true;
            }
        }
    }
}
