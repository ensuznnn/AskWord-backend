using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.Comment;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Queries.GetAllReplies
{

    public class GetAllRepliesQueryHandler : IRequestHandler<GetAllRepliesQuery, Result<PagedResult<CommentResponseDto>>>
    {
        private readonly ICommentService _service;

        public GetAllRepliesQueryHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<PagedResult<CommentResponseDto>>> Handle(GetAllRepliesQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAllRepliesAsync(request.ParentCommentId, request.Page, request.Size,cancellationToken);
        }
    }
}