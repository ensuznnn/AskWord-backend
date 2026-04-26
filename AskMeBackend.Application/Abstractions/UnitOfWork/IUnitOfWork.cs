using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities.Common;
using System;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {

        IWriteRepository<T> WriteRepository<T>() where T : BaseEntity;
        IReadRepository<T> ReadRepository<T>() where T : BaseEntity;

        ICommentReadRepository CommentReadRepository { get; }
        ICommentWriteRepository CommentWriteRepository { get; }

        ICommentStatsReadRepository CommentStatsReadRepository { get; }
        ICommentStatsWriteRepository CommentStatsWriteRepository { get; }

        IWordReadRepository WordReadRepository { get;  }
        IWordWriteRepository WordWriteRepository { get; }

        INotificationReadRepository NotificationReadRepository { get; }
        INotificationWriteRepository NotificationWriteRepository { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}