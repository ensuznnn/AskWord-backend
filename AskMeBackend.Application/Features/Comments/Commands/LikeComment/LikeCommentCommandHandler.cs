using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.DTOs.Comment;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.LikeComment
{
    public class LikeCommentCommandHandler : IRequestHandler<LikeCommentCommand, Result<bool>>
    {
        private readonly ICommentService _service;

        public LikeCommentCommandHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<bool>> Handle(LikeCommentCommand request, CancellationToken cancellationToken)
        {
            return await _service.LikeCommentAsync(request.CommentId,cancellationToken);
        }
    }
}