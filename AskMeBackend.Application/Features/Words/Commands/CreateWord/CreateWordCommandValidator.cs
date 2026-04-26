using FluentValidation;
using AskMeBackend.Application.Features.Word.Commands.CreateWord;

public class CreateWordCommandValidator
    : AbstractValidator<CreateWordCommand>
{
    public CreateWordCommandValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Text is required")
            .MinimumLength(2).WithMessage("Text min 2 characters")
            .MaximumLength(100).WithMessage("Text max 100 characters");

        RuleFor(x => x.Description)
         .NotEmpty().WithMessage("Description is required")
         .MaximumLength(500).WithMessage("Description max 500 characters");

        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("Language is required")
            .MaximumLength(10)
            .Matches("^[a-zA-Z-]+$")
            .WithMessage("Invalid language format");
    }
}