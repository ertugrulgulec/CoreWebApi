using CoreWebApi.Application.DTOs;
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
        /// PostgreSQL veritabanındaki haberleri filtreleme, arama ve sayfalama mantığıyla listeler.
        /// </summary>
        /// <param name="filter">Arama, filtreleme, sıralama ve sayfalama parametrelerini içeren nesne</param>
        /// <returns>Filtrelenmiş ve sayfalanmış haber verisi (TotalRecords, TotalPages, vb.)</returns>
        [HttpGet]
        public async Task<IActionResult> GetNews([FromQuery] NewsFilterRequestDto filter)
        {
            var response = await _newsService.GetPagedNewsAsync(filter);
            return Ok(response);
        }
    }
}