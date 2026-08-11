using CoreWebApi.Application.DTOs;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Domain.Entities;
using CoreWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoreWebApi.Infrastructure.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDbContext _context;

        public NewsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<News> Items, int TotalCount)> GetPagedNewsAsync(NewsFilterRequestDto filter)
        {
            // 1. Sorgunun başlatılması (AsNoTracking ile okuma performansı optimize edilir)
            var query = _context.News.AsNoTracking().AsQueryable();

            // 2. Filtrelerin uygulanması

            // Kelime bazlı arama (Başlık veya spot alanlarında)
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(n => n.Title.ToLower().Contains(searchTerm) || (n.Spot != null && n.Spot.ToLower().Contains(searchTerm)));
            }

            // Domain ID filtresi
            if (filter.DomainId.HasValue)
            {
                query = query.Where(n => n.DomainId == filter.DomainId.Value);
            }

            // Başlangıç tarihi filtresi
            if (filter.StartDate.HasValue)
            {
                query = query.Where(n => n.NewsDate >= filter.StartDate.Value);
            }

            // Bitiş tarihi filtresi
            if (filter.EndDate.HasValue)
            {
                query = query.Where(n => n.NewsDate <= filter.EndDate.Value);
            }

            // 3. Filtreye uyan toplam kayıt sayısının hesaplanması
            var totalCount = await query.CountAsync();

            // 4. Sıralama işlemlerinin uygulanması
            if (filter.IsDescending)
            {
                query = query.OrderByDescending(n => n.NewsDate);
            }
            else
            {
                query = query.OrderBy(n => n.NewsDate);
            }

            // 5. Sayfalama işlemlerinin uygulanması (Skip ve Take)
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}