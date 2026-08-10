namespace CoreWebApi.Application.DTOs
{
    public class PagedResponse<T>
    {
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public IEnumerable<T> Data { get; set; }

        public PagedResponse(IEnumerable<T> data, int currentPage, int pageSize, int totalRecords)
        {
            CurrentPage = currentPage;
            TotalRecords = totalRecords;
            TotalPages = (int)Math.Ceiling((double)totalRecords / (pageSize > 0 ? pageSize : 10));
            Data = data;
        }
    }
}
