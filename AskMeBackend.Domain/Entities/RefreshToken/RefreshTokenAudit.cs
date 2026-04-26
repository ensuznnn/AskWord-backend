using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class RefreshTokenAudit : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public string Action { get; set; } = null!;


        public string TokenHash { get; set; } = null!;
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }

        public DateTime Timestamp { get; set; }
    }
}