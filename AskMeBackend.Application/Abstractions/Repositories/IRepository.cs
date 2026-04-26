using AskMeBackend.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;


namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        DbSet<T> Table { get; }
    }
}
