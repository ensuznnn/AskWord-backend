using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;

namespace AskMeBackend.Application.Features.Word.Queries.GetAllWords
{
    public record GetAllWordsQuery(int? Page, int? Size) : IRequest<Result<PagedResult<WordDto>>>;
}