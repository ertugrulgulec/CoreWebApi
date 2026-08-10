using CoreWebApi.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly IHealthService _healthService;

        public HealthController(IHealthService healthService)
        {
            _healthService = healthService;
        }

        // 1. GET (Read - Okuma): Sunucudan veri veya bilgi getirmek için kullanılır.
        [HttpGet]
        public IActionResult Get()
        {
            var status = _healthService.GetSystemStatus();
            return Ok(status);
        }

        // 2. POST (Create - Oluşturma): Sunucuya yeni bir veri göndermek/eklemek için kullanılır.
        [HttpPost]
        public IActionResult Post()
        {
            return Ok(new { mesaj = "POST metodu çalıştı: Veri ekleme isteği başarıyla alındı." });
        }

        // 3. PUT (Update - Güncelleme): Sunucudaki var olan bir veriyi değiştirmek/güncellemek için kullanılır.
        [HttpPut]
        public IActionResult Put()
        {
            return Ok(new { mesaj = "PUT metodu çalıştı: Veri güncelleme isteği başarıyla alındı." });
        }

        // 4. DELETE (Delete - Silme): Sunucudaki bir veriyi silmek için kullanılır.
        [HttpDelete]
        public IActionResult Delete()
        {
            return Ok(new { mesaj = "DELETE metodu çalıştı: Veri silme isteği başarıyla alındı." });
        }
    }
}