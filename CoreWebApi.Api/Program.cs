using CoreWebApi.Api.BackgroundServices;
using CoreWebApi.Api.Middlewares;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Application.Services;
using CoreWebApi.Infrastructure.Data;
using CoreWebApi.Infrastructure.Repositories;
using CoreWebApi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog Yapılandırması
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Servis ve bağımlılıkların (Dependency Injection) kaydı
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<INewsService, NewsService>();

// Redis Caching Konfigürasyonu
var redisConn = builder.Configuration["Redis:ConnectionString"] ?? "redis-cache:6379,abortConnect=false";
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConn;
    options.InstanceName = "NewsPlatform_";
});
builder.Services.AddSingleton<IRedisCacheService, RedisCacheService>();

// RabbitMQ Background Consumer Service Kaydı
builder.Services.AddHostedService<RabbitMqNewsConsumerService>();

// Otomatik 2 Günlük Veritabanı Temizleme Servis Kaydı
builder.Services.AddHostedService<NewsCleanupBackgroundService>();

// Veritabanı bağlamının (DbContext) PostgreSQL konfigürasyonu ile kaydı
var pgConnStr = builder.Configuration.GetConnectionString("PostgreSQLConnection")
    ?? "Host=postgres-db;Port=5432;Database=ertugrul-test;Username=medusa;Password=RDlSYMiZVibsB4LFa;Ssl Mode=Prefer;Trust Server Certificate=true;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(pgConnStr));

// Controller ve Health Check servisleri
builder.Services.AddControllers();
builder.Services.AddHealthChecks();

// Production ve Development uyumlu CORS Yapılandırması
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://frontend-web:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionCorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger API dokümantasyon servisleri
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Serilog İstek Loglama
app.UseSerilogRequestLogging();

// Merkezi hata yakalama middleware'i
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Health Check Endpoint'i (/health)
app.MapHealthChecks("/health");

// Swagger UI (Dev & Prod erişimi için)
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(app.Environment.IsProduction() ? "ProductionCorsPolicy" : "AllowAll");

app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("CoreWebApi sunucusu başlatılıyor...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "CoreWebApi sunucusu beklenmedik şekilde sonlandı!");
}
finally
{
    Log.CloseAndFlush();
}