using Microsoft.EntityFrameworkCore;

namespace LibraryExercise.Models
{
    public class PaginationList<T>
    {
        public List<T> Items { get; set; }
        public int TotalItems { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; private set; }

        public PaginationList(List<T> items, int count, int pageIndex, int pageSize) 
        { 
            PageIndex = pageIndex;
            Items = items;
            TotalPages = (int)Math.Ceiling(count/(double)pageSize);
            TotalItems = count;
            PageSize = pageSize;
        }

        public bool HasPreviousPage => (PageIndex > 1);
        public bool HasNextPage => (PageIndex < TotalItems);
        public int FirstItemIndex => (PageIndex - 1) * PageSize + 1;
        public int LastItemIndex => Math.Min(PageIndex * PageSize, TotalItems);
        public static async Task<PaginationList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync(); 
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginationList<T>(items, count, pageIndex, pageSize);
        }

    }
}
