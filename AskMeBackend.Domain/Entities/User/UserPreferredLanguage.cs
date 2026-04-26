using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class UserPreferredLanguage : BaseEntity
    {
        public string LanguageCode { get; set; } = null!;

        public Guid UserSettingsId { get; set; } 
        public UserSettings UserSettings { get; set; } = null!;
    }
}
