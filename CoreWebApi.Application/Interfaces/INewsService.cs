using CoreWebApi.Application.DTOs;
using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Interfaces
{
    public interface INewsService
    {
        Task<PagedResponse<News>> GetPagedNewsAsync(int pageNumber, int pageSize);
    }
}
