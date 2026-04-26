using AskMeBackend.Domain.Entities;

namespace AskMeBackend.Domain.Events
{
    public class CommentCreatedEvent : BaseEvent
    {
        public Comment Comment { get; }
        public string CurrentUserId { get; }
        public string CurrentUserName { get; }
        public string TargetUserId { get; }

        public CommentCreatedEvent(Comment comment, string currentUserId, string currentUserName, string targetUserId)
        {
            Comment = comment;
            CurrentUserId = currentUserId;
            CurrentUserName = currentUserName;
            TargetUserId = targetUserId;
        }
    }
}