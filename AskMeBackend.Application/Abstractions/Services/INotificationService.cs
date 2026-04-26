using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs;
using AskMeBackend.Domain.Events;
using System;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface INotificationService
    {
        Task<Result<PagedResult<NotificationResponseDto>>> GetUserAllNotificationAsync(int? page,int? size,CancellationToken cancellationToken);
        Task<Result> MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken);
        Task<Result<int>> GetUnreadCountAsync(CancellationToken cancellationToken);
        Task CreateFromCommentEvent(CommentCreatedEvent e, CancellationToken cancellationToken);
    }
}