using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IWordService
    {

        Task<Result<PagedResult<WordDto>>> GetAllWordsAsync(int? page, int? size,CancellationToken cancellation);
        Task<Result<PagedResult<WordDto>>> GetCurrentUserWordsAsync(int? page, int? size,CancellationToken cancellation); // renamed
        Task<Result<PagedResult<WordDto>>> GetWordsByLanguageAsync(string language, int? page, int? size,CancellationToken cancellationToken);
        Task<Result<WordDto>> GetWordByIdAsync(Guid id, CancellationToken cancellationToken);


        Task<Result<CreateWordResponseDto>> CreateWordAsync(string text, string description, string language, CancellationToken cancellationToken);
        Task<Result<WordDto>> UpdateWordAsync(Guid id, string text, string description, string language, CancellationToken cancellationToken);
        Task<Result<DeleteWordResponseDto>> DeleteWordAsync(Guid id, CancellationToken cancellationToken);
    }
}