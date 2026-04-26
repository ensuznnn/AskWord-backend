using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.Comment;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.Common.Results;


namespace AskMeBackend.Application.Features.Comment.Queries.GetCommentsWithHotScore
{
    public class GetCommentsWithHotScoreQueryHandler : IRequestHandler<GetCommentsWithHotScoreQuery, Result<PagedResult<CommentResponseDto>>>
    {
        private readonly ICommentService _service;

        public GetCommentsWithHotScoreQueryHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<PagedResult<CommentResponseDto>>> Handle(GetCommentsWithHotScoreQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetCommentsWithHotScoreAsync(request.WordId, request.Page, request.Size,cancellationToken);
        }
    }
}