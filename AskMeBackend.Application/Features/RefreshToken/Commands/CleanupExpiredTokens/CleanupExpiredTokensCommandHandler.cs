using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.CleanupExpiredTokens
{

    public class CleanupExpiredTokensCommandHandler : IRequestHandler<CleanupExpiredTokensCommand, Result<CleanupExpiredTokensResponseDto>>
    {
        private readonly IRefreshTokenService _service;

        public CleanupExpiredTokensCommandHandler(IRefreshTokenService service)
        {
            _service = service;
        }

        public async Task<Result<CleanupExpiredTokensResponseDto>> Handle(CleanupExpiredTokensCommand request, CancellationToken cancellationToken)
        {
            return await _service.CleanupExpiredTokensAsync(request.UserId);
        }
    }
}