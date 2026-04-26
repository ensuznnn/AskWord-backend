using AskMeBackend.Application.Common.Results;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var correlationId = Guid.NewGuid();
            _logger.LogError(ex, "Unhandled Exception | CorrelationId: {CorrelationId}", correlationId);

            var error = new Error("Internal", _env.IsDevelopment() ? ex.Message : "An unexpected error occurred", 500);

            var result = Result<object>.Failure(error);


            context.Response.ContentType = "application/json";
            context.Response.StatusCode = error.StatusCode;

            var response = new
            {
                success = result.IsSuccess,
                data = (object?)null,
                message = string.Join("; ", result.Errors.Select(e => e.Message)),
                stackTrace = _env.IsDevelopment() ? ex.StackTrace : null
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(
                    response,
                    new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
                )
            );
        }
    }
}