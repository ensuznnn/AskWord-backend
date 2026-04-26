using MediatR;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;


namespace AskMeBackend.Application.Features.RefreshToken.Commands.SaveRefreshToken
{
    public class SaveRefreshTokenCommand : IRequest<Result<SaveRefreshTokenResponseDto>>
    {
        public string UserId { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }

        public SaveRefreshTokenCommand(string userId, string refreshToken, DateTime expiration)
        {
            UserId = userId;
            RefreshToken = refreshToken;
            Expiration = expiration;
        }
    }
}