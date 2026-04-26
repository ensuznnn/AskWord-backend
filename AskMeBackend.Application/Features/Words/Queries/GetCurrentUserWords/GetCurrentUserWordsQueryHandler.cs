using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Queries.GetCurrentUserWords
{
    public class GetCurrentUserWordsQueryHandler : IRequestHandler<GetCurrentUserWordsQuery, Result<PagedResult<WordDto>>>
    {
        private readonly IWordService _wordService;

        public GetCurrentUserWordsQueryHandler(IWordService wordService)
        {
            _wordService = wordService;
        }

        public async Task<Result<PagedResult<WordDto>>> Handle(GetCurrentUserWordsQuery request, CancellationToken cancellationToken)
        {
            
            return await _wordService.GetCurrentUserWordsAsync(request.Page, request.Size, cancellationToken);
        }
    }
}