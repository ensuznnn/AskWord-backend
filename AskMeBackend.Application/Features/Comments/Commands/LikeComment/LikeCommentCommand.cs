using MediatR;
using AskMeBackend.Application.DTOs.Comment;
using System;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.LikeComment
{
    public record LikeCommentCommand(Guid CommentId) : IRequest<Result<bool>>;
}