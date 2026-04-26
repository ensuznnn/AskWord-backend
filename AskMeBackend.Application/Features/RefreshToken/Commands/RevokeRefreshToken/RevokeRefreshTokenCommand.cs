using MediatR;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RevokeRefreshTokenCommand
{
    public record RevokeRefreshTokenCommand(string UserId, string RefreshToken)
        : IRequest<Result<RevokeRefreshTokenResponseDto>>;
}