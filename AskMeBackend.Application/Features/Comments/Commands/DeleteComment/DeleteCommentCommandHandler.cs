using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.DTOs.Comment;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.DeleteComment
{
    public class DeleteCommentCommandHandler : IRequestHandler<DeleteCommentCommand, Result<bool>>
    {
        private readonly ICommentService _service;

        public DeleteCommentCommandHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<bool>> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
        {
            return await _service.DeleteCommentAsync(request.CommentId,cancellationToken);
        }
    }
}