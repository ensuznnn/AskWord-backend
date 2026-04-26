using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Commands.DeleteWord
{
    public class DeleteWordCommandHandler : IRequestHandler<DeleteWordCommand, Result<DeleteWordResponseDto>>
    {
        private readonly IWordService _wordService;
        public DeleteWordCommandHandler(IWordService wordService) => _wordService = wordService;

        public async Task<Result<DeleteWordResponseDto>> Handle(DeleteWordCommand request, CancellationToken cancellationToken)
        {
            return await _wordService.DeleteWordAsync(request.Id, cancellationToken);
        }
    }
}