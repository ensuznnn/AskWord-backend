using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;
using System;

namespace AskMeBackend.Application.Features.Word.Commands.DeleteWord
{
    public record DeleteWordCommand(Guid Id) : IRequest<Result<DeleteWordResponseDto>>;
}