using CoreWebApi.Application.Interfaces;
using CoreWebApi.Application.Services;
using CoreWebApi.Infrastructure.Data;
using CoreWebApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// News sözleşmelerimizi ve sınıflarını sisteme tanıtıyoruz
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<INewsService, NewsService>();

// Veritabanı bağlamımızı (DbContext) PostgreSQL ayarlarıyla sisteme kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQLConnection")));

// 1. Controller desteğini sisteme ekliyoruz
builder.Services.AddControllers();

// CORS (Cross-Origin Resource Sharing) politikası ekleniyor
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 2. Swagger (Arayüz) desteğini ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// YAZDIĞIMIZ GLOBAL HATA YAKALAYICIYI DEVREYE ALIYORUZ (En üste koyuyoruz ki tüm hataları kapsasın)
app.UseMiddleware<CoreWebApi.Api.Middlewares.ExceptionHandlingMiddleware>();

// 3. Eğer geliştirme ortamındaysak Swagger'ı kullan diyoruz
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 4. Güvenlik ve Yönlendirmeler
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();