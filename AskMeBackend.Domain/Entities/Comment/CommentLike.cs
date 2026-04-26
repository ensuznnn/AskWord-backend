using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class CommentLike : BaseEntity
    {
        public Guid CommentId { get; set; }
        public Comment? Comment { get; set; }

        public string UserId { get; set; } = null!;
        public AppUser? User { get; set; }
    }
}