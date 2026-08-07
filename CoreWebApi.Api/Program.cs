// Yeni oluşturduğumuz Repository ve Service'lerin yollarını (referanslarını) ekliyoruz
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Application.Services;
using CoreWebApi.Application.Services.Implementations;
using CoreWebApi.Application.Services.Interfaces;
using CoreWebApi.Infrastructure.Data;
using CoreWebApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore; // Bu referansın en üstte olduğundan emin ol

var builder = WebApplication.CreateBuilder(args);

// DI Container'a servislerimizi ekliyoruz
builder.Services.AddScoped<IHealthService, HealthService>();

// --- YENİ EKLENEN KISIM BAŞLANGIÇ ---
// Product sözleşmelerimizi ve arka planda çalışacak gerçek sınıflarını sisteme tanıtıyoruz
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Veritabanı bağlamımızı (DbContext) SQL Server ayarlarıyla sisteme kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 1. Controller desteğini sisteme ekliyoruz
builder.Services.AddControllers();

// 2. Swagger (Arayüz) desteğini ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Eğer geliştirme ortamındaysak Swagger'ı kullan diyoruz
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 4. Güvenlik ve Yönlendirmeler
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();