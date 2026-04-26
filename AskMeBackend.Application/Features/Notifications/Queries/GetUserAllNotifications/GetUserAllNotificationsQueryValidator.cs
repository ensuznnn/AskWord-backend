using FluentValidation;
using AskMeBackend.Application.Features.Notification.Queries.GetUserAllNotifications;

public class GetUserAllNotificationsQueryValidator
    : AbstractValidator<GetUserAllNotificationsQuery>
{
    public GetUserAllNotificationsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page must be greater than 0");

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 50)
            .WithMessage("Size must be between 1 and 50");
    }
}