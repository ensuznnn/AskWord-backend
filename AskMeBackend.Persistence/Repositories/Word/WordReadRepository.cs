using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Persistence.Repositories
{
    public class WordReadRepository : ReadRepository<Word>, IWordReadRepository
    {
        public WordReadRepository(AppDbContext context) : base(context)
        {
        }
    }
}
