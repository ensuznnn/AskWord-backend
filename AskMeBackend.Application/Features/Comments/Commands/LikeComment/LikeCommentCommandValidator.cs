using FluentValidation;
using AskMeBackend.Application.Features.Comment.Commands.LikeComment;

public class LikeCommentCommandValidator : AbstractValidator<LikeCommentCommand>
{
    public LikeCommentCommandValidator()
    {
        RuleFor(x => x.CommentId)
            .NotEmpty().WithMessage("CommentId is required");
    }
}