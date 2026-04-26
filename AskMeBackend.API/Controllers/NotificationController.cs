using AskMeBackend.Application.DTOs;
using AskMeBackend.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AskMeBackend.Application.Features.Notification.Commands.MarkNotificationAsRead;
using AskMeBackend.Application.Features.Notification.Queries.GetUnreadNotificationCount;
using AskMeBackend.Application.Features.Notification.Queries.GetUserAllNotifications;

[ApiController]
[Route("api/notifications")]
public class NotificationController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<Result<PagedResult<NotificationResponseDto>>> GetMyNotifications([FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetUserAllNotificationsQuery(page, size));
    }

    [HttpPost("{notificationId}/read")]
    public async Task<Result> MarkAsRead([FromRoute]MarkNotificationAsReadCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpGet("unread-count")]
    public async Task<Result<int>> GetUnreadCount()
    {
        return await _mediator.Send(new GetUnreadNotificationCountQuery());
    }
}