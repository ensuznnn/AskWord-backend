using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public string UserId { get; set; } = null!;
        public string FromUserId { get; set; } = null!;
        public Guid WordId { get; set; }
        public Guid? CommentId { get; set; }
        public string? CommentDetail { get; set; }
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; } = false;

        public AppUser? User { get; set; }
        public AppUser? FromUser { get; set; }
        public Word? Word { get; set; }
        public Comment? Comment { get; set; }
    }
}