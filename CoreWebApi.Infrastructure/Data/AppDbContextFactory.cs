using CoreWebApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CoreWebApi.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Tasarım zamanı (Design-time) EF Core işlemleri için PostgreSQL (Npgsql) bağlantı yapılandırması
            optionsBuilder.UseNpgsql("Host=167.172.198.135;Port=5432;Database=ertugrul-test;Username=medusa;Password=RDlSYMiZVibsB4LFa;Ssl Mode=Require;Trust Server Certificate=true;");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}