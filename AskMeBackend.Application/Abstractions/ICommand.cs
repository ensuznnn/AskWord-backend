using AskMeBackend.Application.Common;
using AskMeBackend.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions
{
    public interface ICommand<T> : IRequest<Result<T>> { }
    
}
