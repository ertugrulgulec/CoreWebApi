using CoreWebApi.Application.Interfaces;
using CoreWebApi.Application.Services;
using CoreWebApi.Infrastructure.Data;
using CoreWebApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servis ve bağımlılıkların (Dependency Injection) kaydı
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<INewsService, NewsService>();

// Veritabanı bağlamının (DbContext) PostgreSQL konfigürasyonu ile kaydı
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSQLConnection")));

// Controller servislerinin eklenmesi
builder.Services.AddControllers();

// CORS (Cross-Origin Resource Sharing) politikası yapılandırması
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger API dokümantasyon servislerinin eklenmesi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Merkezi hata yakalama middleware'i istek hattının en üstüne eklenir
app.UseMiddleware<CoreWebApi.Api.Middlewares.ExceptionHandlingMiddleware>();

// Geliştirme ortamında Swagger arayüzünün etkinleştirilmesi
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Güvenlik ve yönlendirme ara yazılımları
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();