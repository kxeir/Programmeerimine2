using System.Collections.Generic;

namespace KooliProjekt.Application.Infrastructure.Paging
{
    public class PagedResult<T> : PagedResultBase
    {
        public IList<T> Results { get; set; }

        public PagedResult()
        {
            Results = new List<T>();
        }

        public static PagedResult<T> Empty(int currentPage = 1, int pageSize = 10)
        {
            return new PagedResult<T>
            {
                Results = new List<T>(),
                CurrentPage = currentPage < 1 ? 1 : currentPage,
                PageCount = 0,
                PageSize = pageSize < 1 ? 10 : pageSize,
                RowCount = 0
            };
        }
    }
}