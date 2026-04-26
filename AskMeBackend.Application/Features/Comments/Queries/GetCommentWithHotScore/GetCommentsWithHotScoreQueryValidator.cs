using FluentValidation;
using AskMeBackend.Application.Features.Comment.Queries.GetCommentsWithHotScore;

public class GetCommentsWithHotScoreQueryValidator
    : AbstractValidator<GetCommentsWithHotScoreQuery>
{
    public GetCommentsWithHotScoreQueryValidator()
    {
        RuleFor(x => x.WordId)
            .NotEmpty().WithMessage("WordId is required");

        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page must be greater than 0");

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 50)
            .WithMessage("Size must be between 1 and 50");
    }
}