using AskMeBackend.Application.Common.Results;
using MediatR;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RevokeAllTokens
{
    public record RevokeAllTokensCommand(string UserId)
     : IRequest<Result<RevokeRefreshTokenResponseDto>>;
}
