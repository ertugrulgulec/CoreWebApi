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
            // 1. Sorguyu başlatıyoruz (Senin eklediğin AsNoTracking ile performansı koruyarak)
            var query = _context.News.AsNoTracking().AsQueryable();

            // 2. FİLTRELERİ UYGULAMA

            // Kelime Arama (Başlıkta veya spot metninde geçiyorsa)
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(n => n.Title.ToLower().Contains(searchTerm) || n.Spot.ToLower().Contains(searchTerm));
            }

            // Domain ID'ye göre filtreleme
            if (filter.DomainId.HasValue)
            {
                query = query.Where(n => n.DomainId == filter.DomainId.Value);
            }

            // Başlangıç tarihinden sonrasını getir
            if (filter.StartDate.HasValue)
            {
                query = query.Where(n => n.NewsDate >= filter.StartDate.Value);
            }

            // Bitiş tarihinden öncesini getir
            if (filter.EndDate.HasValue)
            {
                query = query.Where(n => n.NewsDate <= filter.EndDate.Value);
            }

            // 3. TOPLAM KAYIT SAYISI (Filtrelere takılan haberlerin sayısını alıyoruz)
            var totalCount = await query.CountAsync();

            // 4. SIRALAMA (Eskiden yeniye veya yeniden eskiye)
            if (filter.IsDescending)
            {
                query = query.OrderByDescending(n => n.NewsDate); // En yeniler üstte
            }
            else
            {
                query = query.OrderBy(n => n.NewsDate); // En eskiler üstte
            }

            // 5. SAYFALAMA VE VERİTABANINA GİTME (Skip ve Take)
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}