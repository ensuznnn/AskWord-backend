using MediatR;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RefreshToken
{
    public record RefreshTokenCommand()
     : IRequest<Result<RefreshTokenResponseDto>>;
}