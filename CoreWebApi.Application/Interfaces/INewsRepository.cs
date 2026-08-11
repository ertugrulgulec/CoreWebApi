using CoreWebApi.Application.DTOs;
using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Interfaces
{
    public interface INewsRepository
    {
        Task<(IEnumerable<News> Items, int TotalCount)> GetPagedNewsAsync(NewsFilterRequestDto filter);
    }
}