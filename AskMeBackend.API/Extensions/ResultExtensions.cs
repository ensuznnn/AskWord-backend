// File: Application/Common/Results/ResultExtensions.cs
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AskMeBackend.Application.Common.Results
{
    public static class ResultExtensions
    {
        public static IActionResult ToActionResult<T>(this Result<T> result)
        {
            var statusCode = result.IsSuccess
                ? 200
                : result.Errors.FirstOrDefault()?.StatusCode ?? 400;

            return new ObjectResult(new
            {
                success = result.IsSuccess,
                data = result.IsSuccess ? result.Value : default(T),
                message = result.IsSuccess ? result.Message : result.GetErrorsAsString(),
                errors = result.IsSuccess ? null : result.Errors.Select(e => new { e.Code, e.Message }),
                statusCode
            })
            {
                StatusCode = statusCode
            };
        }

        public static IActionResult ToActionResult(this Result result)
        {
            var statusCode = result.IsSuccess
                ? 200
                : result.Errors.FirstOrDefault()?.StatusCode ?? 400;

            return new ObjectResult(new
            {
                success = result.IsSuccess,
                data = (object?)null,
                message = result.IsSuccess ? result.Message : result.GetErrorsAsString(),
                errors = result.IsSuccess ? null : result.Errors.Select(e => new { e.Code, e.Message }),
                statusCode
            })
            {
                StatusCode = statusCode
            };
        }
    }
}