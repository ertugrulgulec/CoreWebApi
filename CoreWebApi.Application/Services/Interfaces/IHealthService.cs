namespace CoreWebApi.Application.Services.Interfaces
{
    public interface IHealthService
    {
        // Controller'ın çağıracağı metodun sadece şablonunu (imzasını) buraya yazıyoruz
        object GetSystemStatus();
    }
}
