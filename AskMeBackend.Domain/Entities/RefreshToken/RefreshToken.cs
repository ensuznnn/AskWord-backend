using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; }

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public bool IsRevoked { get; set; } = false;
        public bool IsUsed { get; set; } = false;

        public DateTime? UsedAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public string? DeviceInfo { get; set; }
    }
}