using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using AskMeBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class WordService : IWordService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;

    public WordService(IUnitOfWork unitOfWork, IUserContext userContext)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
    }

    public async Task<Result<PagedResult<WordDto>>> GetAllWordsAsync(int? page,int? size,CancellationToken cancellationToken)
    {
        var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

        var query = _unitOfWork
            .ReadRepository<Word>()
            .GetAll(false)
            .OrderByDescending(w => w.CreatedAt);

        var result = await query.ToPagedResultAsync(
            pageNumber,
            sizeNumber,
            w => new WordDto(w.Id.ToString(), w.Text, w.Description, w.Language),
            cancellationToken
        );

        return Result<PagedResult<WordDto>>.Success(result);
    }

    public async Task<Result<PagedResult<WordDto>>> GetCurrentUserWordsAsync(int? page, int? size, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<PagedResult<WordDto>>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;
        var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

        var query = _unitOfWork.ReadRepository<Word>()
            .GetWhere(w => w.UserId == currentUserId)
            .OrderBy(w => w.CreatedAt);

        var pagedResult = await query.ToPagedResultAsync(
            pageNumber,
            sizeNumber,
            w => new WordDto(w.Id.ToString(), w.Text, w.Description, w.Language),
            cancellationToken
        );

        return Result<PagedResult<WordDto>>.Success(pagedResult);
    }

    public async Task<Result<PagedResult<WordDto>>> GetWordsByLanguageAsync(string language, int? page, int? size, CancellationToken cancellationToken)
    {
        var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

        var query = _unitOfWork.ReadRepository<Word>()
            .GetWhere(w => w.Language == language)
            .OrderBy(w => w.Text);

        var result = await query.ToPagedResultAsync(
            pageNumber,
            sizeNumber,
            w => new WordDto(w.Id.ToString(), w.Text, w.Description, w.Language),
            cancellationToken
        );

        return Result<PagedResult<WordDto>>.Success(result);
    }

    public async Task<Result<WordDto>> GetWordByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var word = await _unitOfWork.ReadRepository<Word>().GetByIdAsync(id,false, cancellationToken);
        if (word == null) return Result<WordDto>.Failure(Error.NotFound("Word not found"));

        return Result<WordDto>.Success(new WordDto(word.Id.ToString(), word.Text, word.Description, word.Language));
    }

    public async Task<Result<CreateWordResponseDto>> CreateWordAsync(string text, string description, string language, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<CreateWordResponseDto>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;

        var word = new Word
        {
            UserId = currentUserId!,
            Text = text,
            Description = description,
            Language = language
        };

        await _unitOfWork.WriteRepository<Word>().AddAsync(word, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateWordResponseDto>.Success(
            new CreateWordResponseDto(word.Id.ToString(), word.Text, word.Description, word.Language)
        );
    }

    public async Task<Result<WordDto>> UpdateWordAsync(Guid id, string text, string description, string language, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<WordDto>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;

        var word = await _unitOfWork.ReadRepository<Word>().GetByIdAsync(id, false, cancellationToken);
        if (word == null) return Result<WordDto>.Failure(Error.NotFound("Word not found"));
        if (word.UserId != currentUserId) return Result<WordDto>.Failure(Error.Unauthorized("Only word owner can update word."));

        word.Text = text;
        word.Description = description;
        word.Language = language;

        _unitOfWork.WriteRepository<Word>().Update(word);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<WordDto>.Success(new WordDto(word.Id.ToString(), word.Text, word.Description, word.Language));
    }

    public async Task<Result<DeleteWordResponseDto>> DeleteWordAsync(Guid id, CancellationToken cancellationToken)
    {
        var userIdResult = _userContext.GetUserId();
        if (!userIdResult.IsSuccess)
            return Result<DeleteWordResponseDto>.Failure(Error.Unauthorized(userIdResult.Message!));

        var currentUserId = userIdResult.Value;

        var word = await _unitOfWork.ReadRepository<Word>().GetByIdAsync(id,false, cancellationToken);
        if (word == null) return Result<DeleteWordResponseDto>.Failure(Error.NotFound("Word not found"));
        if (word.UserId != currentUserId) return Result<DeleteWordResponseDto>.Failure(Error.Unauthorized("Only word owner can delete word."));

        _unitOfWork.WriteRepository<Word>().Delete(word);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteWordResponseDto>.Success(new DeleteWordResponseDto(id.ToString()));
    }

}