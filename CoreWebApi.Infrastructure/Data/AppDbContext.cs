using CoreWebApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreWebApi.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<News> News { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<News>(entity =>
            {
                entity.ToTable("news");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DomainId).HasColumnName("domain_id");
                entity.Property(e => e.UrlId).HasColumnName("url_id");
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Spot).HasColumnName("spot");
                entity.Property(e => e.Content).HasColumnName("content");
                entity.Property(e => e.NewsUrl).HasColumnName("news_url");
                entity.Property(e => e.NewsDate).HasColumnName("news_date");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });
        }
    }
}