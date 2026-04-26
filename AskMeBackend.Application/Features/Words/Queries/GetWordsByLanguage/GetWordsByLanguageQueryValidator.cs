using FluentValidation;
using AskMeBackend.Application.Features.Word.Queries.GetWordsByLanguage;

public class GetWordsByLanguageQueryValidator
    : AbstractValidator<GetWordsByLanguageQuery>
{
    public GetWordsByLanguageQueryValidator()
    {
        RuleFor(x => x.Language)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 100);
    }
}