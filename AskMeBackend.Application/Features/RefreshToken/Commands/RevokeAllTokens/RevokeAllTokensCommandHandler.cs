using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RevokeAllTokens
{
    public class RevokeAllTokensCommandHandler : IRequestHandler<RevokeAllTokensCommand, Result<RevokeRefreshTokenResponseDto>>
    {
        private readonly IRefreshTokenService _service;

        public RevokeAllTokensCommandHandler(IRefreshTokenService service)
        {
            _service = service;
        }

        public async Task<Result<RevokeRefreshTokenResponseDto>> Handle(RevokeAllTokensCommand request, CancellationToken cancellationToken)
        {
            return await _service.RevokeAllTokensAsync(request.UserId);
        }
    }
}