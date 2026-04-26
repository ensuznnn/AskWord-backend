using MediatR;
using AskMeBackend.Application.DTOs.Comment;
using System;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Queries.GetCommentsWithHotScore
{

    public record GetCommentsWithHotScoreQuery(
      Guid WordId,
      int? Page,
      int? Size) : IRequest<Result<PagedResult<CommentResponseDto>>>;
}