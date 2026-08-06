using CoreWebApi.Application.Services.Interfaces;

namespace CoreWebApi.Application.Services.Implementations
{
    // HealthService, IHealthService'in kurallarına uymak zorundadır
    public class HealthService : IHealthService
    {
        public object GetSystemStatus()
        {
            // İleride veritabanı sorguları vb. işlemler burada yapılacak
            return new
            {
                Status = "Healthy",
                Message = "Servis katmanı başarıyla bağlandı ve Dependency Injection çalışıyor!",
                Timestamp = DateTime.UtcNow
            };
        }
    }
}