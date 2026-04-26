using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Queries.GetAllWords
{
    public class GetAllWordsQueryHandler : IRequestHandler<GetAllWordsQuery, Result<PagedResult<WordDto>>>
    {
        private readonly IWordService _wordService;
        public GetAllWordsQueryHandler(IWordService wordService) => _wordService = wordService;

        public async Task<Result<PagedResult<WordDto>>> Handle(GetAllWordsQuery request, CancellationToken cancellationToken)
        {
            return await _wordService.GetAllWordsAsync(request.Page, request.Size, cancellationToken);
        }
    }
}