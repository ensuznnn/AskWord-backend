using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Queries.GetWordById
{
    public class GetWordByIdQueryHandler : IRequestHandler<GetWordByIdQuery, Result<WordDto>>
    {
        private readonly IWordService _wordService;
        public GetWordByIdQueryHandler(IWordService wordService) => _wordService = wordService;

        public async Task<Result<WordDto>> Handle(GetWordByIdQuery request, CancellationToken cancellationToken)
        {
            return await _wordService.GetWordByIdAsync(request.Id, cancellationToken);
        }
    }
}