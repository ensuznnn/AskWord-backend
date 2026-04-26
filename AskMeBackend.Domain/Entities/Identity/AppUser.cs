using Microsoft.AspNetCore.Identity;

namespace AskMeBackend.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public ICollection<RefreshToken>? RefreshTokens { get; set; }
    }
}