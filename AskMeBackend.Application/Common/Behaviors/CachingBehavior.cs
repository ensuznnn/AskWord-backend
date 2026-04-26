using MediatR;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Common.Behaviors
{
    public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IMemoryCache _cache;
        public CachingBehavior(IMemoryCache cache) => _cache = cache;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var key = request.GetHashCode().ToString();

            if (_cache.TryGetValue(key, out TResponse cachedResponse))
            {
                return cachedResponse;
            }

            var response = await next();
            _cache.Set(key, response, TimeSpan.FromMinutes(5));

            return response;
        }
    }
}
