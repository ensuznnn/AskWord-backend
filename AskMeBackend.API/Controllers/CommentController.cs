using AskMeBackend.Application.DTOs.Comment;
using AskMeBackend.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AskMeBackend.Application.Features.Comment.Commands.AddComment;
using AskMeBackend.Application.Features.Comment.Commands.DeleteComment;
using AskMeBackend.Application.Features.Comment.Commands.LikeComment;
using AskMeBackend.Application.Features.Comment.Queries.GetAllReplies;
using AskMeBackend.Application.Features.Comment.Queries.GetCommentLikes;
using AskMeBackend.Application.Features.Comment.Queries.GetCommentsWithHotScore;

[ApiController]
[Route("api/comments")]
public class CommentController : ControllerBase
{
    private readonly IMediator _mediator;
    public CommentController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<Result<CommentResponseDto>> AddComment([FromBody] AddCommentCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("{commentId}/like")]
    public async Task<Result<bool>> LikeComment([FromRoute] Guid commentId)
    {
        return await _mediator.Send(new LikeCommentCommand(commentId));
    }

    [HttpGet("/api/words/{wordId}/comments")]
    public async Task<Result<PagedResult<CommentResponseDto>>> GetCommentsWithHotScore([FromRoute] Guid wordId,[FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetCommentsWithHotScoreQuery(wordId, page, size));
    }

    [HttpDelete("{commentId}")]
    public async Task<Result<bool>> DeleteComment([FromRoute] Guid commentId)
    {
        return await _mediator.Send(new DeleteCommentCommand(commentId));
    }

    [HttpGet("{commentId}/replies")]
    public async Task<Result<PagedResult<CommentResponseDto>>> GetAllReplies([FromRoute] Guid commentId,[FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetAllRepliesQuery(commentId, page, size));
    }

    [HttpGet("{commentId}/likes")]
    public async Task<Result<PagedResult<CommentLikedUserDto>>> GetCommentLikes([FromRoute] Guid commentId,[FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetCommentLikesQuery(commentId, page, size));
    }
}