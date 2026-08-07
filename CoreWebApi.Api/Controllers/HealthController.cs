using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        // 1. GET (Read - Okuma): Sunucudan veri veya bilgi getirmek için kullanılır.
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { mesaj = "GET metodu çalıştı: Sistem durumu sağlıklı." });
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