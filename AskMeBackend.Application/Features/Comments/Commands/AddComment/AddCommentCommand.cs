using MediatR;
using AskMeBackend.Application.DTOs.Comment;
using System;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.AddComment
{

    public record AddCommentCommand(
    Guid WordId,
    string CommentText,
    Guid? ParentCommentId = null) : IRequest<Result<CommentResponseDto>>;

}