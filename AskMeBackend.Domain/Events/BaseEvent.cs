using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Domain.Events
{
    public abstract class BaseEvent :INotification
    {
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
    }
}
