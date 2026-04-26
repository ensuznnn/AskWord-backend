using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Word;

namespace AskMeBackend.Application.Features.Word.Commands.CreateWord
{
    public record CreateWordCommand(string Text, string Description, string Language)
    : IRequest<Result<CreateWordResponseDto>>;
}