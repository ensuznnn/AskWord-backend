using FluentValidation;
using AskMeBackend.Application.Features.Word.Queries.GetAllWords;

public class GetAllWordsQueryValidator
    : AbstractValidator<GetAllWordsQuery>
{
    public GetAllWordsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0);

        RuleFor(x => x.Size)
            .InclusiveBetween(1, 100);
    }
}