using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

public class CommentCreatedEventHandler : INotificationHandler<CommentCreatedEvent>
{
    private readonly INotificationService _notificationService;

    public CommentCreatedEventHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(CommentCreatedEvent notification, CancellationToken cancellationToken)
    {
        await _notificationService.CreateFromCommentEvent(notification, cancellationToken);
    }
}