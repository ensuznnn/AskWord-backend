using FluentValidation;
using AskMeBackend.Application.Features.Word.Queries.GetCurrentUserWords;

public class GetCurrentUserWordsQueryValidator
    : AbstractValidator<GetCurrentUserWordsQuery>
{
    public GetCurrentUserWordsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 100)
            .WithMessage("Size must be between 1 and 100");
    }
}