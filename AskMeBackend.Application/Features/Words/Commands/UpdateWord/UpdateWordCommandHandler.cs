using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Commands.UpdateWord
{
    public class UpdateWordCommandHandler : IRequestHandler<UpdateWordCommand, Result<WordDto>>
    {
        private readonly IWordService _wordService;
        public UpdateWordCommandHandler(IWordService wordService) => _wordService = wordService;

        public async Task<Result<WordDto>> Handle(UpdateWordCommand request, CancellationToken cancellationToken)
        {
            return await _wordService.UpdateWordAsync(request.Id, request.Text, request.Description, request.Language, cancellationToken);
        }
    }
}