using FluentValidation;
using AskMeBackend.Application.Features.Notification.Commands.MarkNotificationAsRead;

public class MarkNotificationAsReadCommandValidator
    : AbstractValidator<MarkNotificationAsReadCommand>
{
    public MarkNotificationAsReadCommandValidator()
    {
        RuleFor(x => x.NotificationId)
            .NotEmpty().WithMessage("NotificationId is required");
    }
}