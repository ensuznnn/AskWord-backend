namespace AskMeBackend.Application.Common.Results
{
    public static class PaginationHelper
    {
        public static (int page, int size) GetPagination(int? page, int? size)
        {
            var pageNumber = page.GetValueOrDefault(1);
            var sizeNumber = size.GetValueOrDefault(10);

            if (pageNumber < 1) pageNumber = 1;
            if (sizeNumber < 1) sizeNumber = 10;

            return (pageNumber, sizeNumber);
        }
    }
}