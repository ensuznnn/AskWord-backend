using System.Collections.Generic;
using System.Linq;

namespace AskMeBackend.Application.Common.Results
{
    public abstract class BaseResult
    {
        public abstract bool IsSuccess { get; }
        public abstract IReadOnlyList<Error> Errors { get; }

        public string GetErrorsAsString()
            => Errors != null && Errors.Any()
                ? string.Join("; ", Errors.Select(e => e.Message))
                : string.Empty;
    }
}