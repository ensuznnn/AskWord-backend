using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System;

namespace AskMeBackend.Application.Features.Word.Commands.UpdateWord
{
    public record UpdateWordCommand(Guid Id, string Text, string Description, string Language)
     : IRequest<Result<WordDto>>;

}