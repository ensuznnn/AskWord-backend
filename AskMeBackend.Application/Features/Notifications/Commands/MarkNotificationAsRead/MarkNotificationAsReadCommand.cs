using MediatR;
using AskMeBackend.Application.Common.Results;
using System;

namespace AskMeBackend.Application.Features.Notification.Commands.MarkNotificationAsRead
{
    public record MarkNotificationAsReadCommand(Guid NotificationId)
    : IRequest<Result>;

}