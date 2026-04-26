using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.Common.Interfaces;
using AskMeBackend.Application.Abstractions;

namespace AskMeBackend.Application.Common.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, Result<TResponse>>
        where TRequest : ICommand<TResponse>
    {
        private readonly IAppDbContext _dbContext;
        public TransactionBehavior(IAppDbContext dbContext) => _dbContext = dbContext;

        public async Task<Result<TResponse>> Handle(TRequest request, RequestHandlerDelegate<Result<TResponse>> next, CancellationToken cancellationToken)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var response = await next();

                if (response.IsSuccess)
                    await _dbContext.SaveChangesAsync(cancellationToken);

                await _dbContext.Database.CommitTransactionAsync(cancellationToken);
                return response;
            }
            catch
            {
                await _dbContext.Database.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}