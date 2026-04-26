using AskMeBackend.Domain.Entities.Common;
using AskMeBackend.Domain.Events;

namespace AskMeBackend.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public string Text { get; set; } = null!;
        public Guid WordId { get; set; }
        public string UserId { get; set; } = null!;
        public Guid? ParentCommentId { get; set; }


        public AppUser? User { get; set; }
        public Word? Word { get; set; }
        public Comment? ParentComment { get; set; }
        public List<Comment>? Replies { get; set; }
        public CommentStats? CommentStats { get; set; }

        public void RaiseCreatedEvent(string currentUserId, string currentUserName, string targetUserId)
        {
            if (!string.IsNullOrEmpty(targetUserId) && targetUserId != currentUserId)
            {
                var @event = new CommentCreatedEvent(this, currentUserId, currentUserName, targetUserId);
                AddDomainEvent(@event);
            }
        }
    }
}