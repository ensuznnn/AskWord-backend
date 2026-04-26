using AskMeBackend.Application.DTOs.Token;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Domain.Entities;

namespace AskMeBackend.Application.Abstractions.Token
{
    public interface ITokenHandler
    {
        TokenDto CreateAccessToken(int accessSeconds, int refreshSeconds, AppUser user);
        string CreateRefreshToken();
        
    }
}