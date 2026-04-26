using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs;
using System;

namespace AskMeBackend.Application.Features.Notification.Queries.GetUserAllNotifications
{
    public record GetUserAllNotificationsQuery(int? Page, int? Size)
    : IRequest<Result<PagedResult<NotificationResponseDto>>>;
}