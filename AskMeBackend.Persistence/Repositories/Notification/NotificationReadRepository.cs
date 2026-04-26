using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;

namespace AskMeBackend.Persistence.Repositories
{
    public class NotificationReadRepository : ReadRepository<Notification>, INotificationReadRepository
    {
        
        public NotificationReadRepository(AppDbContext context) : base(context) { }
    }
}
