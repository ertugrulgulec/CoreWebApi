using CoreWebApi.Application.DTOs;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;

namespace CoreWebApi.Application.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _newsRepository;

        public NewsService(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public async Task<PagedResponse<News>> GetPagedNewsAsync(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _newsRepository.GetPagedNewsAsync(pageNumber, pageSize);

            return new PagedResponse<News>(items, pageNumber, pageSize, totalCount);
        }
    }
}
