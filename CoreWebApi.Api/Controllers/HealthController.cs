using Microsoft.AspNetCore.Mvc;

namespace CoreWebApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var response = new
            {
                Status = "Healthy",
                Message = "CoreWebApi sistemi sorunsuz çalışıyor.",
                Timestamp = DateTime.UtcNow
            };

            return Ok(response);
        }
    }
}