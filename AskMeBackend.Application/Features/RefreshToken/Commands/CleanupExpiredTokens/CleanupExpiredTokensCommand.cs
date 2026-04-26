using MediatR;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.CleanupExpiredTokens
{
    public record CleanupExpiredTokensCommand(string UserId)
     : IRequest<Result<CleanupExpiredTokensResponseDto>>;
}