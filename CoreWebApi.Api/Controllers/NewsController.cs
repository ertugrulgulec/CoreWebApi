using CoreWebApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        /// <summary>
        /// PostgreSQL veritabanındaki haberleri sayfalama (pagination) mantığıyla listeler.
        /// </summary>
        /// <param name="pageNumber">Sayfa Numarası (Varsayılan: 1)</param>
        /// <param name="pageSize">Sayfadaki Kayıt Sayısı (Varsayılan: 10)</param>
        /// <returns>Paginated haber verisi (TotalRecords, TotalPages, CurrentPage vb.)</returns>
        [HttpGet]
        public async Task<IActionResult> GetNews([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _newsService.GetPagedNewsAsync(page, pageSize);
            return Ok(response);
        }
    }
}
