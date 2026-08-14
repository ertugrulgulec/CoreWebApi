using CoreWebApi.Application.DTOs;
using CoreWebApi.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreWebApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HaberlerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HaberlerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/haberler/ara?keyword=yapay+zeka&category=Teknoloji
        [HttpGet("ara")]
        public async Task<IActionResult> HaberAra([FromQuery] string? keyword, [FromQuery] string? category)
        {
            var query = _context.News.AsNoTracking().AsQueryable();

            // 1. Arama Kelimesi Filtresi (Başlık, Spot veya İçerikte arar)
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var lowerKeyword = keyword.ToLower();
                query = query.Where(h => h.Title.ToLower().Contains(lowerKeyword) ||
                                         (h.Spot != null && h.Spot.ToLower().Contains(lowerKeyword)) ||
                                         (h.Content != null && h.Content.ToLower().Contains(lowerKeyword)));
            }

            // En yeni haberler en üstte gelecek şekilde sıralama
            var rawNews = await query
                .OrderByDescending(h => h.NewsDate)
                .Take(50)
                .ToListAsync();

            var index = 0;
            var haberler = rawNews.Select(h =>
            {
                index++;
                var icerik = h.Content ?? string.Empty;
                var spot = !string.IsNullOrEmpty(h.Spot)
                    ? h.Spot
                    : (icerik.Length > 140 ? icerik.Substring(0, 140) + "..." : icerik);

                return new HaberDto
                {
                    Id = h.Id,
                    Baslik = h.Title,
                    Icerik = icerik,
                    Ozet = spot,
                    Tarih = h.NewsDate,
                    Kategori = string.IsNullOrWhiteSpace(category) || category == "Tüm Haberler" ? "Gündem" : category,
                    Kaynak = "Web Crawler",
                    GorselUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?q=80&w=1000&auto=format&fit=crop",
                    Url = h.NewsUrl,
                    MansetMi = index <= 5,
                    OkumaSuresi = $"{Math.Max(2, icerik.Length / 250)} dk",
                    OkunmaSayisi = 1000 + (h.Id * 37) % 9000
                };
            }).ToList();

            return Ok(haberler);
        }
    }
}