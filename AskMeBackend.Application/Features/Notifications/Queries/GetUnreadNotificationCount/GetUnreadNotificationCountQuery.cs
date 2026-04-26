namespace AskMeBackend.Application.Features.Notification.Queries.GetUnreadNotificationCount
{
    using MediatR;
    using AskMeBackend.Application.Common.Results;

    public record GetUnreadNotificationCountQuery() : IRequest<Result<int>>;

}