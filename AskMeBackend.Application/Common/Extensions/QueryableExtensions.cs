using Microsoft.EntityFrameworkCore;
using AskMeBackend.Application.Common.Results;

public static class QueryableExtensions
{
    public static async Task<PagedResult<TDto>> ToPagedResultAsync<TEntity, TDto>(this IQueryable<TEntity> query,int page,    int size,      Func<TEntity, TDto> selector,CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        size = size < 1 ? 10 : size;

        var totalItems = await query.CountAsync(cancellationToken);

        int skip = (page - 1) * size;
        var entities = await query
            .Skip(skip)
            .Take(size)
            .ToListAsync(cancellationToken);

        var items = entities.Select(selector).ToList();

        var pagination = new Pagination
        {
            Page = page,
            PageSize = size,
            TotalItems = totalItems
        };

        return new PagedResult<TDto>(items, pagination);
    }
}