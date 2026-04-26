using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Comment;
using System;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface ICommentService
    {
        Task<Result<CommentResponseDto>> AddCommentAsync(Guid wordId,string commentText,Guid? parentCommentId = null,CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteCommentAsync(Guid commentId,CancellationToken cancellationToken);
        Task<Result<bool>> LikeCommentAsync(Guid commentId,CancellationToken cancellationToken);
        Task<Result<PagedResult<CommentResponseDto>>> GetCommentsWithHotScoreAsync(Guid wordId,int? page,int? size, CancellationToken cancellationToken);
        Task<Result<PagedResult<CommentResponseDto>>> GetAllRepliesAsync(Guid parentCommentId,int? page,int? size,CancellationToken cancellationToken);
        Task<Result<PagedResult<CommentLikedUserDto>>> GetCommentLikesAsync(Guid commentId,int? page,int? size, CancellationToken cancellationToken);
    }
}