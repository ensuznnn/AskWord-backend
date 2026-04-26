using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Comment;
using AskMeBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace AskMeBackend.Persistence.Services
{
    public class CommentService : ICommentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;
        private readonly ICommentRankingService _commentRankingService;
        private readonly IUserContext _userContext;

        public CommentService(IUnitOfWork unitOfWork,IUserService userService,ICommentRankingService commentRankingService,IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
            _commentRankingService = commentRankingService;
            _userContext = userContext;
        }

        private string GetUserName(AppUser? user) => user?.UserName ?? "Unknown";
        private int GetReplyCount(Comment comment) => comment.Replies?.Count(r => !r.IsDeleted) ?? 0;
        private int GetLikeCount(Comment comment) => comment.CommentStats?.LikeCount ?? 0;

        public async Task<Result<CommentResponseDto>> AddCommentAsync(Guid wordId,string commentText,Guid? parentCommentId = null,CancellationToken cancellationToken = default)
        {
            Comment? parentComment = null;

            if (parentCommentId != null)
            {
                var parentCommentGuid = parentCommentId;

                parentComment = await _unitOfWork.CommentReadRepository
                    .GetWhere(c => c.Id == parentCommentGuid)
                    .Include(c => c.CommentStats)
                    .FirstOrDefaultAsync(cancellationToken);

                if (parentComment == null)
                    return Result<CommentResponseDto>.Failure(Error.NotFound("Parent comment not found"));

                if (parentComment.IsDeleted)
                    return Result<CommentResponseDto>.Failure(Error.Forbidden("Cannot reply to a deleted comment"));

                wordId = parentComment.WordId;
            }

            var word = await _unitOfWork.WordReadRepository.GetByIdAsync(wordId);

            if (word == null)
                return Result<CommentResponseDto>.Failure(Error.NotFound("Word not found"));

            var currentUserResult = await _userService.GetCurrentUserAsync();

            if (!currentUserResult.IsSuccess)
                return Result<CommentResponseDto>.Failure(Error.Unauthorized("Login to comment"));

            var currentUser = currentUserResult.Value!;

            var comment = new Comment
            {
                Text = commentText,
                WordId = wordId,
                UserId = currentUser.Id,
                ParentCommentId = parentComment?.Id,
                CreatedAt = DateTime.UtcNow,
                CommentStats = new CommentStats
                {
                    LikeCount = 0,
                    ReplyCount = 0
                }
            };

            await _unitOfWork.CommentWriteRepository.AddAsync(comment);

            if (parentComment != null)
            {
                var stats = await _unitOfWork.CommentStatsReadRepository
                    .GetWhere(x => x.CommentId == parentComment.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (stats == null)
                {
                    stats = new CommentStats
                    {
                        CommentId = parentComment.Id,
                        ReplyCount = 1,
                        LikeCount = 0
                    };

                    await _unitOfWork.CommentStatsWriteRepository.AddAsync(stats);
                }
                else
                {
                    stats.ReplyCount += 1;
                    _unitOfWork.CommentStatsWriteRepository.Update(stats);
                }
            }

            string targetUserId = parentComment != null
                ? parentComment.UserId.ToString()
                : word.UserId;

            comment.RaiseCreatedEvent(currentUser.Id, currentUser.UserName, targetUserId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var hotScore = comment.CommentStats != null
                ? _commentRankingService.CalculateHotScore(
                    comment.CommentStats.LikeCount,
                    comment.CreatedAt)
                : 0;

            var responseDto = new CommentResponseDto(
                comment.Id,
                comment.Text,
                comment.WordId,
                currentUser.Id.ToString(),
                currentUser.UserName,
                comment.CreatedAt,
                comment.IsDeleted,
                comment.ParentCommentId,
                GetReplyCount(comment),
                GetLikeCount(comment),
                new List<CommentPreviewDto>(),
                new List<CommentResponseDto>(),
                hotScore
            );

            return Result<CommentResponseDto>.Success(responseDto, "Comment added successfully");
        }

        public async Task<Result<bool>> LikeCommentAsync(Guid commentId, CancellationToken cancellationToken)
        {
            var userIdResult = _userContext.GetUserId();

            if (!userIdResult.IsSuccess)
                return Result<bool>.Failure(Error.Unauthorized(userIdResult.Message!));

            var currentUserId = userIdResult.Value;

            var comment = await _unitOfWork.CommentReadRepository
                .GetWhere(c => c.Id == commentId)
                .FirstOrDefaultAsync();

            if (comment == null)
                return Result<bool>.Failure(Error.NotFound("Comment not found"));

            if (comment.IsDeleted)
                return Result<bool>.Failure(Error.Forbidden("Cannot like a deleted comment"));

            if (comment.UserId == currentUserId)
                return Result<bool>.Failure(Error.Forbidden("Cannot like own comment"));

            var isLiked = await _unitOfWork.CommentWriteRepository.LikeCommentAsync(commentId, currentUserId!,cancellationToken);

            return Result<bool>.Success(isLiked, isLiked ? "Comment liked" : "Like removed");
        }

        public async Task<Result<PagedResult<CommentResponseDto>>> GetCommentsWithHotScoreAsync(Guid wordId,int? page,int? size,CancellationToken cancellationToken)
        {
            var (pageNumber, pageSize) = PaginationHelper.GetPagination(page, size);
            var query = _unitOfWork.CommentReadRepository
                .GetRootCommentsWithPreview(wordId)
                .OrderByDescending(c => c.CreatedAt)
                .ThenBy(c => c.Id)
                .Select(c => new
                {
                    Comment = c,
                    User = c.User,
                    CommentStats = c.CommentStats,

                    PreviewReply = c.Replies!
                        .Where(r => !r.IsDeleted)
                        .OrderBy(r => r.CreatedAt)
                        .Select(r => new
                        {
                            r.Id,
                            r.Text,
                            r.User,
                            r.UserId,
                            r.CreatedAt,
                            r.IsDeleted
                        })
                        .FirstOrDefault()
                });
                

            var pagedResult = await query.ToPagedResultAsync(
                pageNumber,
                pageSize,
                c => new CommentResponseDto(
                    c.Comment.Id,
                    c.Comment.IsDeleted ? "This comment deleted." : c.Comment.Text,
                    c.Comment.WordId,
                    c.Comment.UserId.ToString(),
                    GetUserName(c.User),
                    c.Comment.CreatedAt,
                    c.Comment.IsDeleted,
                    c.Comment.ParentCommentId,
                    c.CommentStats != null ? c.CommentStats.ReplyCount : 0,
                    c.CommentStats != null ? c.CommentStats.LikeCount : 0,
                    c.PreviewReply != null
                        ? new List<CommentPreviewDto>
                        {
                    new CommentPreviewDto(
                        c.PreviewReply.Id,
                        c.PreviewReply.IsDeleted ? "This comment deleted." : c.PreviewReply.Text,
                        GetUserName(c.PreviewReply.User),
                        c.PreviewReply.UserId,
                        c.PreviewReply.CreatedAt,
                        c.PreviewReply.IsDeleted,
                        c.CommentStats != null ? c.CommentStats.ReplyCount : 0
                    )
                        }
                        : new List<CommentPreviewDto>(),

                    new List<CommentResponseDto>(),

                    c.CommentStats != null
                        ? _commentRankingService.CalculateHotScore(
                            c.CommentStats.LikeCount,
                            c.Comment.CreatedAt)
                        : 0
                )
            );

            return Result<PagedResult<CommentResponseDto>>.Success(pagedResult);
        }

        public async Task<Result<bool>> DeleteCommentAsync(Guid commentId,CancellationToken cancellationToken)
        {
            var userIdResult = _userContext.GetUserId();

            if (!userIdResult.IsSuccess)
                return Result<bool>.Failure(Error.Unauthorized(userIdResult.Message!));

            var currentUserId = userIdResult.Value;

            var comment = await _unitOfWork.CommentReadRepository
                .GetWhere(c => c.Id == commentId)
                .FirstOrDefaultAsync();

            if (comment == null)
                return Result<bool>.Failure(Error.NotFound("Comment not found"));

            if (comment.IsDeleted)
                return Result<bool>.Failure(Error.Forbidden("Comment already deleted"));

            if (comment.UserId != currentUserId)
                return Result<bool>.Failure(Error.Forbidden("You cannot delete this comment"));

            comment.IsDeleted = true;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true, "Comment deleted");
        }

        public async Task<Result<PagedResult<CommentResponseDto>>> GetAllRepliesAsync(Guid parentCommentId,int? page,int? size,CancellationToken cancellationToken)
        {
            var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

            var query = _unitOfWork.CommentReadRepository
                .GetRepliesByParentId(parentCommentId)
                .OrderBy(c => c.CreatedAt)
                .ThenBy(c => c.Id)
                .Select(r => new
                {
                    Reply = r,
                    User = r.User,
                    CommentStats = r.CommentStats
                });

            var pagedResult = await query.ToPagedResultAsync(
                pageNumber,
                sizeNumber,
                r => new CommentResponseDto(
                    r.Reply.Id,
                    r.Reply.IsDeleted ? "This comment deleted." : r.Reply.Text,
                    r.Reply.WordId,
                    r.Reply.UserId.ToString(),
                    GetUserName(r.User),
                    r.Reply.CreatedAt,
                    r.Reply.IsDeleted,
                    r.Reply.ParentCommentId,
                    r.CommentStats != null ? r.CommentStats.ReplyCount : 0,
                    r.CommentStats != null ? r.CommentStats.LikeCount : 0,
                    new List<CommentPreviewDto>(),
                    new List<CommentResponseDto>(),
                    r.CommentStats != null
                        ? _commentRankingService.CalculateHotScore(
                            r.CommentStats.LikeCount,
                            r.Reply.CreatedAt)
                        : 0
                )
            );

            return Result<PagedResult<CommentResponseDto>>.Success(pagedResult);
        }

        public async Task<Result<PagedResult<CommentLikedUserDto>>> GetCommentLikesAsync(Guid commentId, int? page, int? size,CancellationToken cancellationToken)
        {
            var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);
            var query = _unitOfWork.CommentReadRepository
                .GetLikesByCommentId(commentId)
                .OrderByDescending(l => l.CreatedAt)
                .ThenBy(l => l.UserId);

            var pagedResult = await query.ToPagedResultAsync(
                pageNumber,
                sizeNumber,
                l => new CommentLikedUserDto(l.UserId.ToString(), GetUserName(l.User))
            );

            return Result<PagedResult<CommentLikedUserDto>>.Success(pagedResult);
        }
    }
}