using FluentValidation;
using AskMeBackend.Application.Features.Comment.Commands.AddComment;

public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.WordId)
            .NotEmpty().WithMessage("WordId is required");

        RuleFor(x => x.CommentText)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Comment text is required")
            .Must(t => !string.IsNullOrWhiteSpace(t))
            .WithMessage("Comment cannot be whitespace")
            .MinimumLength(2).WithMessage("Comment must be at least 2 characters")
            .MaximumLength(1000).WithMessage("Comment cannot exceed 1000 characters");

        RuleFor(x => x.ParentCommentId)
            .Must(id => id == null || id != Guid.Empty)
            .WithMessage("Invalid parent comment id");
    }
}