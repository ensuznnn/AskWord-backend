using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities.Common;
using AskMeBackend.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Persistence.Repositories
{
    public class WriteRepository<T> : IWriteRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        public WriteRepository(AppDbContext context) => _context = context;

        public DbSet<T> Table => _context.Set<T>();

        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            await Table.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default)
        {
            foreach (var entity in entities)
                entity.CreatedAt = DateTime.UtcNow;

            await Table.AddRangeAsync(entities, cancellationToken);
        }

        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            Table.Update(entity);
        }

        public void Delete(T entity) => Table.Remove(entity);

        public async Task<bool> DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await Table.FindAsync(new object[] { id }, cancellationToken);
            if (entity == null) return false;
            Table.Remove(entity);
            return true;
        }

        public void DeleteRange(List<T> entities) => Table.RemoveRange(entities);

        public async Task<int> DeleteWhereAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await Table.Where(predicate).ExecuteDeleteAsync(cancellationToken);
        }

        public async Task<int> UpdateWhereAsync(Expression<Func<T, bool>> predicate, Action<T> updateAction, CancellationToken cancellationToken = default)
        {
            var entities = await Table.Where(predicate).ToListAsync(cancellationToken);
            entities.ForEach(updateAction);
            Table.UpdateRange(entities);
            return entities.Count;
        }
    }
}