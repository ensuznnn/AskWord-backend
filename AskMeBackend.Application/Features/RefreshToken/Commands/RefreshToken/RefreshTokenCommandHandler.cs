using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenResponseDto>>
    {
        private readonly IRefreshTokenService _service;

        public RefreshTokenCommandHandler(IRefreshTokenService service)
        {
            _service = service;
        }

        public async Task<Result<RefreshTokenResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _service.RefreshTokenAsync();
        }
    }
}