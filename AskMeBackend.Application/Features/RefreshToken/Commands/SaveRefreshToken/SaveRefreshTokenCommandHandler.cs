using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Application.Features.RefreshToken.Commands.SaveRefreshToken
{
    public class SaveRefreshTokenCommandHandler : IRequestHandler<SaveRefreshTokenCommand, Result<SaveRefreshTokenResponseDto>>
    {
        private readonly IRefreshTokenService _service;

        public SaveRefreshTokenCommandHandler(IRefreshTokenService service)
        {
            _service = service;
        }

        public async Task<Result<SaveRefreshTokenResponseDto>> Handle(SaveRefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await _service.SaveRefreshTokenAsync(request.UserId, request.RefreshToken, request.Expiration);
        }
    }
}