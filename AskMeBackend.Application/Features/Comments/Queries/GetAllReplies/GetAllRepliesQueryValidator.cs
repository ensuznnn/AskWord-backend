using FluentValidation;
using AskMeBackend.Application.Features.Comment.Queries.GetAllReplies;

public class GetAllRepliesQueryValidator : AbstractValidator<GetAllRepliesQuery>
{
    public GetAllRepliesQueryValidator()
    {
        RuleFor(x => x.ParentCommentId)
            .NotEmpty().WithMessage("ParentCommentId is required");

        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 50);
    }
}