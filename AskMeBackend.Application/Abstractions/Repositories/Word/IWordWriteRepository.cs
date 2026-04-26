using AskMeBackend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface IWordWriteRepository : IWriteRepository<Word>
    {
    }
}
