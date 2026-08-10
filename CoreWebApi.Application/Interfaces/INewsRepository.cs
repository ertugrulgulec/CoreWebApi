using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Interfaces
{
    public interface INewsRepository
    {
        Task<(IEnumerable<News> Items, int TotalCount)> GetPagedNewsAsync(int pageNumber, int pageSize);
    }
}
