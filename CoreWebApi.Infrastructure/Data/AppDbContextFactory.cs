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

            var connStr = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
                ?? "Host=postgres-db;Port=5432;Database=ertugrul-test;Username=medusa;Password=RDlSYMiZVibsB4LFa;Ssl Mode=Prefer;Trust Server Certificate=true;";
            optionsBuilder.UseNpgsql(connStr);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}