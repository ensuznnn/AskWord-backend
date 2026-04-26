using AskMeBackend.Application.DTOs.Word;
using AskMeBackend.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AskMeBackend.Application.Features.Word.Commands.CreateWord;
using AskMeBackend.Application.Features.Word.Commands.DeleteWord;
using AskMeBackend.Application.Features.Word.Commands.UpdateWord;
using AskMeBackend.Application.Features.Word.Queries.GetAllWords;
using AskMeBackend.Application.Features.Word.Queries.GetCurrentUserWords;
using AskMeBackend.Application.Features.Word.Queries.GetWordById;
using AskMeBackend.Application.Features.Word.Queries.GetWordsByLanguage;

[ApiController]
[Route("api/words")]
public class WordController : ControllerBase
{
    private readonly IMediator _mediator;

    public WordController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<Result<PagedResult<WordDto>>> GetAllWords([FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetAllWordsQuery(page, size));
    }

    [HttpGet("language/{language}")]
    public async Task<Result<PagedResult<WordDto>>> GetWordsByLanguage([FromRoute] string language,[FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetWordsByLanguageQuery(language, page, size));
    }

    [HttpGet("{id}")]
    public async Task<Result<WordDto>> GetWordById([FromRoute] Guid id)
    {
        return await _mediator.Send(new GetWordByIdQuery(id));
    }

    [HttpPost]
    public async Task<Result<CreateWordResponseDto>> CreateWord([FromBody] CreateWordCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<Result<WordDto>> UpdateWord([FromRoute] Guid id,[FromBody] UpdateWordCommand command)
    {
        var commandWithId = command with { Id = id };
        return await _mediator.Send(commandWithId);
    }

    [HttpDelete("{id}")]
    public async Task<Result<DeleteWordResponseDto>> DeleteWord(
        [FromRoute] Guid id)
    {
        return await _mediator.Send(new DeleteWordCommand(id));
    }

    [HttpGet("me")]
    public async Task<Result<PagedResult<WordDto>>> GetCurrentUserWords([FromQuery] int page = 1,[FromQuery] int size = 10)
    {
        return await _mediator.Send(new GetCurrentUserWordsQuery(page, size));
    }
}