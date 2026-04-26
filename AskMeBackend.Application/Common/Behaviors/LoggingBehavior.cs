using MediatR;
using Microsoft.Extensions.Logging;
using AskMeBackend.Application.Common.Results;
using System.Diagnostics;

namespace AskMeBackend.Application.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
       where TRequest : IRequest<TResponse>
       where TResponse : BaseResult
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger) => _logger = logger;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var correlationId = Guid.NewGuid();
            var stopwatch = Stopwatch.StartNew();
            _logger.LogInformation("➡️ Handling {Request} | CorrelationId: {CorrelationId}", typeof(TRequest).Name, correlationId);

            try
            {
                var response = await next();
                stopwatch.Stop();

                if (response.IsSuccess)
                    _logger.LogInformation("✅ {Request} SUCCESS | {ElapsedMs}ms | CorrelationId: {CorrelationId}", typeof(TRequest).Name, stopwatch.ElapsedMilliseconds, correlationId);
                else
                    _logger.LogWarning("⚠️ {Request} FAILED | {ElapsedMs}ms | Errors: {Errors} | CorrelationId: {CorrelationId}", typeof(TRequest).Name, stopwatch.ElapsedMilliseconds, response.GetErrorsAsString(), correlationId);

                return response;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "❌ {Request} EXCEPTION | {ElapsedMs}ms | CorrelationId: {CorrelationId}", typeof(TRequest).Name, stopwatch.ElapsedMilliseconds, correlationId);
                throw;
            }
        }
    }
}