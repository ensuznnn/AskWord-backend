using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RevokeRefreshTokenCommand
{
    public class RevokeRefreshTokenCommandHandler : IRequestHandler<RevokeRefreshTokenCommand, Result<RevokeRefreshTokenResponseDto>>
    {
        private readonly IRefreshTokenService _service;

        public RevokeRefreshTokenCommandHandler(IRefreshTokenService service)
        {
            _service = service;
        }

        public async Task<Result<RevokeRefreshTokenResponseDto>> Handle(RevokeRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _service.RevokeRefreshTokenAsync(request.UserId, request.RefreshToken);
        }
    }
}