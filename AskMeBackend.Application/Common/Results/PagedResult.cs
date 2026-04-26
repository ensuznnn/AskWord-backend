namespace AskMeBackend.Application.Common.Results
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; }
        public Pagination Pagination { get; }

        public PagedResult(IEnumerable<T> items, Pagination pagination)
        {
            Items = items.ToList();
            Pagination = pagination;
        }
    }
}