using CoreWebApi.Application.Services.Interfaces;
using CoreWebApi.Application.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// DI Container'a servisimizi ekliyoruz
builder.Services.AddScoped<IHealthService, HealthService>();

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