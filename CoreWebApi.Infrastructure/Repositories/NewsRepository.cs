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

        public async Task<(IEnumerable<News> Items, int TotalCount)> GetPagedNewsAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _context.News.CountAsync();

            var items = await _context.News
                .AsNoTracking()
                .OrderByDescending(n => n.NewsDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
