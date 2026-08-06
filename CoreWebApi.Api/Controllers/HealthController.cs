using CoreWebApi.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IHealthService _healthService;

        // Dependency Injection (Constructor Injection) tam olarak burada yapılıyor.
        // Sisteme "Bana bir IHealthService ver" diyoruz.
        public HealthController(IHealthService healthService)
        {
            _healthService = healthService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // Artık veriyi Controller'da üretmiyoruz, servisten alıyoruz
            var result = _healthService.GetSystemStatus();
            return Ok(result);
        }
    }
}