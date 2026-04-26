using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using MediatR;

namespace AskMeBackend.Application.Features.Word.Queries.GetCurrentUserWords
{
    public record GetCurrentUserWordsQuery(int? Page, int? Size)
        : IRequest<Result<PagedResult<WordDto>>>;
}