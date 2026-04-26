using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.Comment;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.Common.Results;


namespace AskMeBackend.Application.Features.Comment.Queries.GetCommentLikes
{
    public class GetCommentLikesQueryHandler : IRequestHandler<GetCommentLikesQuery, Result<PagedResult<CommentLikedUserDto>>>
    {
        private readonly ICommentService _service;

        public GetCommentLikesQueryHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<PagedResult<CommentLikedUserDto>>> Handle(GetCommentLikesQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetCommentLikesAsync(request.CommentId, request.Page, request.Size, cancellationToken);
        }
    }
}