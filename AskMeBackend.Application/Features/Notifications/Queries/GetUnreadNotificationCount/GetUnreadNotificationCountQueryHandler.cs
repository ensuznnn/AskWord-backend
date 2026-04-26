namespace AskMeBackend.Application.Features.Notification.Queries.GetUnreadNotificationCount
{
    using MediatR;
    using AskMeBackend.Application.Abstractions.Services;
    using AskMeBackend.Application.Common.Results;
    using System.Threading;
    using System.Threading.Tasks;

    public class GetUnreadNotificationCountQueryHandler : IRequestHandler<GetUnreadNotificationCountQuery, Result<int>>
    {
        private readonly INotificationService _notificationService;

        public GetUnreadNotificationCountQueryHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<Result<int>> Handle(GetUnreadNotificationCountQuery request, CancellationToken cancellationToken)
        {
            return await _notificationService.GetUnreadCountAsync(cancellationToken);
        }
    }
}