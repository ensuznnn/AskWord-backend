using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Notification.Queries.GetUserAllNotifications
{
    public class GetUserAllNotificationsQueryHandler : IRequestHandler<GetUserAllNotificationsQuery, Result<PagedResult<NotificationResponseDto>>>
    {
        private readonly INotificationService _notificationService;

        public GetUserAllNotificationsQueryHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<Result<PagedResult<NotificationResponseDto>>> Handle(GetUserAllNotificationsQuery request, CancellationToken cancellationToken)
        {
            return await _notificationService.GetUserAllNotificationAsync(request.Page,request.Size, cancellationToken);
        }
    }
}