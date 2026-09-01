using CoreWebApi.Application.DTOs;
using CoreWebApi.Application.Interfaces;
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
        private readonly IRedisCacheService _cacheService;

        public HaberlerController(AppDbContext context, IRedisCacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        // GET: api/haberler/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            string cacheKey = $"news_detail_{id}";
            var cachedNews = await _cacheService.GetAsync<HaberDto>(cacheKey);
            if (cachedNews != null)
            {
                return Ok(cachedNews);
            }

            var haber = await _context.News.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
            if (haber == null)
            {
                return NotFound(new { message = "Haber bulunamadı." });
            }

            var icerik = haber.Content ?? string.Empty;
            var spot = !string.IsNullOrEmpty(haber.Spot)
                ? haber.Spot
                : (icerik.Length > 140 ? icerik.Substring(0, 140) + "..." : icerik);

            var haberDto = new HaberDto
            {
                Id = haber.Id,
                Baslik = haber.Title,
                Icerik = icerik,
                Ozet = spot,
                Tarih = haber.NewsDate,
                Kategori = "Gündem",
                Kaynak = "Web Crawler",
                GorselUrl = "https://images.unsplash.com/photo-1618005182384-a83a8bd57fbe?q=80&w=1000&auto=format&fit=crop",
                Url = haber.NewsUrl,
                MansetMi = false,
                OkumaSuresi = $"{Math.Max(2, icerik.Length / 250)} dk",
                OkunmaSayisi = 1000 + (haber.Id * 37) % 9000
            };

            await _cacheService.SetAsync(cacheKey, haberDto, TimeSpan.FromMinutes(10));

            return Ok(haberDto);
        }

        // GET: api/haberler/ara?keyword=yapay+zeka&category=Teknoloji
        [HttpGet("ara")]
        public async Task<IActionResult> HaberAra([FromQuery] string? keyword, [FromQuery] string? category)
        {
            string cacheKey = $"news_search_{keyword?.ToLower() ?? "all"}_{category?.ToLower() ?? "all"}";
            var cachedList = await _cacheService.GetAsync<List<HaberDto>>(cacheKey);
            if (cachedList != null && cachedList.Count > 0)
            {
                return Ok(cachedList);
            }

            var query = _context.News.AsNoTracking().AsQueryable();

            // Son 2 güne ait haberlerin filtrelenmesi (2 günlük haber tutma kuralı)
            var cutOffDate = DateTime.UtcNow.AddDays(-2);
            query = query.Where(h => (h.NewsDate != default ? h.NewsDate : h.CreatedAt) >= cutOffDate);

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

            if (haberler.Count > 0)
            {
                await _cacheService.SetAsync(cacheKey, haberler, TimeSpan.FromMinutes(5));
            }

            return Ok(haberler);
        }
    }
}