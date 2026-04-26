using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace AskMeBackend.Application.Common.Results
{
    public sealed class Result : BaseResult
    {
        public override bool IsSuccess { get; }
        public override IReadOnlyList<Error> Errors { get; }
        public string? Message { get; }

        public Result(bool isSuccess, IReadOnlyList<Error>? errors = null, string? message = null)
        {
            IsSuccess = isSuccess;
            Errors = errors ?? ImmutableList<Error>.Empty;
            Message = message;
        }

        public static Result Success(string? message = null) => new(true, null, message);
        public static Result Failure(Error error) => new(false, new[] { error }.ToImmutableList());
        public static Result Failure(IEnumerable<Error> errors) => new(false, errors.ToImmutableList());
    }

    public sealed class Result<T> : BaseResult
    {
        public override bool IsSuccess { get; }
        public T? Value { get; }
        public override IReadOnlyList<Error> Errors { get; }
        public string? Message { get; }

        public Result(bool isSuccess, T? value = default, IReadOnlyList<Error>? errors = null, string? message = null)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors ?? ImmutableList<Error>.Empty;
            Message = message;
        }

        public static Result<T> Success(T value, string? message = null) => new(true, value, null, message);
        public static Result<T> Failure(Error error) => new(false, default, new[] { error }.ToImmutableList());
        public static Result<T> Failure(IEnumerable<Error> errors) => new(false, default, errors.ToImmutableList());
    }
}