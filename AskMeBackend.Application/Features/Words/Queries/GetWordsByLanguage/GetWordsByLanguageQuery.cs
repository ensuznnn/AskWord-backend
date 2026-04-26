using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;

namespace AskMeBackend.Application.Features.Word.Queries.GetWordsByLanguage
{
    public record GetWordsByLanguageQuery(string Language, int? Page, int? Size) : IRequest<Result<PagedResult<WordDto>>>;
}