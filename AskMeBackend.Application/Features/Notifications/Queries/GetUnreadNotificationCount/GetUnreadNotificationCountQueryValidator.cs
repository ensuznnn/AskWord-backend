using FluentValidation;
using AskMeBackend.Application.Features.Notification.Queries.GetUnreadNotificationCount;

public class GetUnreadNotificationCountQueryValidator
    : AbstractValidator<GetUnreadNotificationCountQuery>
{
    public GetUnreadNotificationCountQueryValidator()
    {

    }
}