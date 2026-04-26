using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Domain.Entities.Common;
using AskMeBackend.Persistence.Contexts;
using AskMeBackend.Persistence.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IMediator _mediator;

        public UnitOfWork(AppDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;

            CommentReadRepository = new CommentReadRepository(_context);
            CommentWriteRepository = new CommentWriteRepository(_context);

            CommentStatsReadRepository = new CommentStatsReadRepository(_context);
            CommentStatsWriteRepository = new CommentStatsWriteRepository(_context);

            WordReadRepository = new WordReadRepository(_context);
            WordWriteRepository = new WordWriteRepository(_context);

            NotificationReadRepository = new NotificationReadRepository(_context);
            NotificationWriteRepository = new NotificationWriteRepository(_context);
        }

        public IWriteRepository<T> WriteRepository<T>() where T : BaseEntity => new WriteRepository<T>(_context);
        public IReadRepository<T> ReadRepository<T>() where T : BaseEntity => new ReadRepository<T>(_context);

        public ICommentReadRepository CommentReadRepository { get; private set; }
        public ICommentWriteRepository CommentWriteRepository { get; private set; }

        public ICommentStatsReadRepository CommentStatsReadRepository { get; private set; }
        public ICommentStatsWriteRepository CommentStatsWriteRepository { get; private set; }

        public IWordReadRepository WordReadRepository { get; private set; }
        public IWordWriteRepository WordWriteRepository { get; private set; }

        public INotificationWriteRepository NotificationWriteRepository { get; private set; }
        public INotificationReadRepository NotificationReadRepository { get; private set; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await _context.SaveChangesAsync(cancellationToken);

            var entitiesWithEvents = _context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.Entity.DomainEvents.Any())
                .Select(e => e.Entity)
                .ToList();

            foreach (var entity in entitiesWithEvents)
            {
                var domainEventsCopy = entity.DomainEvents.ToList();
                foreach (var domainEvent in domainEventsCopy)
                {
                    await _mediator.Publish(domainEvent, cancellationToken);
                }
                entity.ClearDomainEvents();
            }

            return result;
        }

        public void Dispose() => _context.Dispose();
    }
}