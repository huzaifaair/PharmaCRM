namespace CRM_V5_API.DataAccess.CommonObjects
{
    public class PaginatedResult<T>
    {
        public List<T> Data { get; set; } // Current page data
        public int PageNumber { get; set; } // Current page number
        public int PageSize { get; set; } // Number of items per page
        public int TotalCount { get; set; } // Total items in dataset
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize); // Calculated total pages
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public PaginatedResult(List<T> data, int pageNumber, int pageSize, int totalCount)
        {
            Data = data;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
        }
    }
}
