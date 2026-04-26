using FluentValidation;
using AskMeBackend.Application.Features.Word.Commands.UpdateWord;

public class UpdateWordCommandValidator
    : AbstractValidator<UpdateWordCommand>
{
    public UpdateWordCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Word id is required");

        RuleFor(x => x.Text)
            .MaximumLength(100)
            .When(x => x.Text != null)
            .WithMessage("Text max 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => x.Description != null);

        RuleFor(x => x.Language)
            .MaximumLength(10)
            .Matches("^[a-zA-Z-]+$")
            .When(x => x.Language != null);
    }
}