using MediatR;
using AskMeBackend.Application.DTOs.Comment;
using System;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.DeleteComment
{
    public record DeleteCommentCommand(
     Guid CommentId) : IRequest<Result<bool>>;
}