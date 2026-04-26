using FluentValidation;
using AskMeBackend.Application.Features.Comment.Queries.GetCommentLikes;

public class GetCommentLikesQueryValidator : AbstractValidator<GetCommentLikesQuery>
{
    public GetCommentLikesQueryValidator()
    {
        RuleFor(x => x.CommentId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 50);
    }
}