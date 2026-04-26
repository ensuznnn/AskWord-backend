using FluentValidation;
using AskMeBackend.Application.Features.Word.Queries.GetWordById;

public class GetWordByIdQueryValidator
    : AbstractValidator<GetWordByIdQuery>
{
    public GetWordByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Word id is required");
    }
}