using CoreWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoreWebApi.Api.BackgroundServices
{
    public class NewsCleanupBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NewsCleanupBackgroundService> _logger;
        private readonly TimeSpan _period = TimeSpan.FromHours(1);

        public NewsCleanupBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<NewsCleanupBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("[News Cleanup Service] Started. Execution interval: {Period}", _period);

            // Uygulama başlarken hemen ilk temizliği çalıştırıyoruz
            await CleanOldNewsAsync(stoppingToken);

            using var timer = new PeriodicTimer(_period);
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
            {
                await CleanOldNewsAsync(stoppingToken);
            }
        }

        private async Task CleanOldNewsAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var cutOffDate = DateTime.UtcNow.AddDays(-2);

                // Tarihi (NewsDate veya CreatedAt) 2 günden eski olan haberleri sorguluyoruz
                var oldNews = await dbContext.News
                    .Where(n => (n.NewsDate != default ? n.NewsDate : n.CreatedAt) < cutOffDate)
                    .ToListAsync(cancellationToken);

                if (oldNews.Count > 0)
                {
                    dbContext.News.RemoveRange(oldNews);
                    var deletedCount = await dbContext.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("[News Cleanup Service] 2 günden eski {Count} adet haber başarıyla veritabanından silindi.", deletedCount);
                }
                else
                {
                    _logger.LogInformation("[News Cleanup Service] Temizlenecek 2 günden eski haber bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[News Cleanup Service] Eski haberler temizlenirken bir hata oluştu.");
            }
        }
    }
}
