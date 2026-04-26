using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Domain.Events;
using Microsoft.EntityFrameworkCore;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;

    public NotificationService(IUnitOfWork unitOfWork, IUserContext userContext)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
    }

  

    public async Task<Result<PagedResult<NotificationResponseDto>>> GetUserAllNotificationAsync(int? page,int? size,CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<PagedResult<NotificationResponseDto>>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;
        var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

        var query = _unitOfWork.ReadRepository<Notification>()
            .GetWhere(n => n.UserId == currentUserId)
            .Include(n => n.FromUser)
            .Include(n => n.Word)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id);

        var pagedResult = await query.ToPagedResultAsync(
            pageNumber,
            sizeNumber,
            n => new NotificationResponseDto(
                n.Id,
                n.WordId,
                n.Message,
                n.IsRead,
                n.FromUser?.UserName ?? "Unknown",
                n.Word?.Text ?? "Unknown",
                n.CommentDetail,
                n.CreatedAt
            ),
            cancellationToken
        );

        return Result<PagedResult<NotificationResponseDto>>.Success(pagedResult);
    }

    public async Task<Result> MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;

        var notification = await _unitOfWork.ReadRepository<Notification>().GetByIdAsync(notificationId,true, cancellationToken);
        if (notification == null)
            return Result.Failure(Error.NotFound("Notification not found"));

        if (notification.UserId != currentUserId)
            return Result.Failure(Error.Unauthorized("Not allowed"));

        notification.IsRead = true;
        _unitOfWork.WriteRepository<Notification>().Update(notification);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success("Notification marked as read");
    }

    public async Task<Result<int>> GetUnreadCountAsync(CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<int>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;

        var count = await _unitOfWork.ReadRepository<Notification>()
            .GetWhere(n => n.UserId == currentUserId && !n.IsRead)
            .CountAsync(cancellationToken);

        return Result<int>.Success(count);
    }

    public async Task CreateFromCommentEvent(CommentCreatedEvent e, CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.NotificationReadRepository
            .GetWhere(n =>
                n.CommentId == e.Comment.Id &&
                n.UserId == e.TargetUserId)
            .AnyAsync(cancellationToken);

        if (exists)
            return;

        var notif = new Notification
        {
            CommentId = e.Comment.Id,
            WordId = e.Comment.WordId,
            UserId = e.TargetUserId,
            FromUserId = e.CurrentUserId,
            Message = $"{e.CurrentUserName} commented on your word",
            CommentDetail = e.Comment.Text,
            CreatedAt = DateTime.UtcNow,
            IsRead = false
        };

        await _unitOfWork.NotificationWriteRepository.AddAsync(notif, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}