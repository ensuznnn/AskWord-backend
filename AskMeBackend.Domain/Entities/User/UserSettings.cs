using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class UserSettings : BaseEntity
    {

        public Guid UserProfileId { get; set; } 
        public UserProfile? UserProfile { get; set; }

        public string MainLanguage { get; set; } = "en";


        public ICollection<UserPreferredLanguage> PreferredLanguages { get; set; } = new List<UserPreferredLanguage>();

        public string TimeZone { get; set; } = "UTC";
    }
}
