using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class Word : BaseEntity
    {
        public string Text { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Language { get; set; } = "en";
        public string? AudioPath { get; set; }

        public string UserId { get; set; } = null!;
        public AppUser? User { get; set; }

        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}