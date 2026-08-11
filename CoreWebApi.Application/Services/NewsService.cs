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

        public async Task<PagedResponse<News>> GetPagedNewsAsync(NewsFilterRequestDto filter)
        {
            // Senin yazdığın o harika güvenlik/doğrulama kuralını DTO üzerinden uyguluyoruz
            if (filter.Page < 1) filter.Page = 1;
            if (filter.PageSize < 1) filter.PageSize = 10;
            if (filter.PageSize > 100) filter.PageSize = 100;

            // Filtre paketini (DTO) olduğu gibi Repository'e gönderiyoruz
            var (items, totalCount) = await _newsRepository.GetPagedNewsAsync(filter);

            // Dönen verileri ve DTO'daki sayfa bilgilerini kullanarak yanıtımızı oluşturuyoruz
            return new PagedResponse<News>(items, filter.Page, filter.PageSize, totalCount);
        }
    }
}