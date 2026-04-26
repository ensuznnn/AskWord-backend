using AskMeBackend.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Services
{
    public interface IUserContext
    {
        Result<string> GetUserId();
        Result<string> GetRefreshToken();
    }
}
