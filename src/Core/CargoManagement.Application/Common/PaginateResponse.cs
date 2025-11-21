namespace CargoManagement.Application.Common
{
    public class PaginateResponse<T>
    {
        public IReadOnlyList<T>? Data { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }

        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
}
