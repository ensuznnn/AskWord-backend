using AskMeBackend.Domain.Entities.Common;

namespace AskMeBackend.Domain.Entities
{
    public class CommentStats : BaseEntity
    {
        public Guid CommentId { get; set; }
        public int ReplyCount { get; set; } = 0;
        public int LikeCount { get; set; } = 0;

        public Comment? Comment { get; set; }
    }
}