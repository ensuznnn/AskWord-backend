using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Word.Queries.GetWordsByLanguage
{
    public class GetWordsByLanguageQueryHandler : IRequestHandler<GetWordsByLanguageQuery, Result<PagedResult<WordDto>>>
    {
        private readonly IWordService _wordService;
        public GetWordsByLanguageQueryHandler(IWordService wordService) => _wordService = wordService;

        public async Task<Result<PagedResult<WordDto>>> Handle(GetWordsByLanguageQuery request, CancellationToken cancellationToken)
        {
            return await _wordService.GetWordsByLanguageAsync(request.Language, request.Page, request.Size, cancellationToken);
        }
    }
}