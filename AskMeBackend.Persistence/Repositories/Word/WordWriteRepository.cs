using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;


namespace AskMeBackend.Persistence.Repositories
{
    public class WordWriteRepository : WriteRepository<Word>, IWordWriteRepository
    {
        public WordWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
