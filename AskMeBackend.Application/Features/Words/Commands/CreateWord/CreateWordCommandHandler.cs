using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using AskMeBackend.Application.Features.Word.Commands.CreateWord;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class CreateWordCommandHandler : IRequestHandler<CreateWordCommand, Result<CreateWordResponseDto>>
{
    private readonly IWordService _wordService;

    public CreateWordCommandHandler(
        IWordService wordService)
    {
        _wordService = wordService;
    }

    public async Task<Result<CreateWordResponseDto>> Handle(CreateWordCommand request, CancellationToken cancellationToken)
    {    
        return await _wordService.CreateWordAsync(request.Text, request.Description,request.Language,cancellationToken
        );
    }
}