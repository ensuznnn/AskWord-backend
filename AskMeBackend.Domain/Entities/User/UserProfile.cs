using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class UserProfile : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; } 

        public UserSettings? Settings { get; set; }
    }
}
