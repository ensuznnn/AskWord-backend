using FluentValidation;
using AskMeBackend.Application.Features.Users.Queries.GetUserProfile;

public class GetUserProfileQueryValidator
    : AbstractValidator<GetUserProfileQuery>
{
    public GetUserProfileQueryValidator()
    {
        RuleFor(x => x).NotNull();
    }
}