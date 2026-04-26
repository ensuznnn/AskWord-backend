using FluentValidation;
using AskMeBackend.Application.Features.Word.Commands.DeleteWord;

public class DeleteWordCommandValidator
    : AbstractValidator<DeleteWordCommand>
{
    public DeleteWordCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Word id is required");
    }
}