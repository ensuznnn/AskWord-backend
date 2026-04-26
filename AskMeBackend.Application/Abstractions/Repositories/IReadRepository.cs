using AskMeBackend.Domain.Entities.Common;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface IReadRepository<T> where T : BaseEntity
    {
        IQueryable<T> GetAll(bool tracking = true);
        Task<T?> GetByIdAsync(Guid id, bool tracking = true, CancellationToken cancellationToken = default);
        Task<T?> GetSingleAsync(Expression<Func<T, bool>> predicate, bool tracking = true, CancellationToken cancellationToken = default);
        IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate, bool tracking = true);
    }
}