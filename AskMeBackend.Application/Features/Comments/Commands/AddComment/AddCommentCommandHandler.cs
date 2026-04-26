using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;
using AskMeBackend.Application.DTOs.Comment;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.Comment.Commands.AddComment
{
    public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, Result<CommentResponseDto>>
    {
        private readonly ICommentService _service;

        public AddCommentCommandHandler(ICommentService service)
        {
            _service = service;
        }

        public async Task<Result<CommentResponseDto>> Handle(AddCommentCommand request, CancellationToken cancellationToken)
        {
            return await _service.AddCommentAsync(request.WordId, request.CommentText, request.ParentCommentId);
        }
    }
}