using System.Net;
using System.Text.Json;

namespace CoreWebApi.Api.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // İsteği boru hattındaki bir sonraki middleware bileşenine iletir
                await _next(context);
            }
            catch (Exception ex)
            {
                // Oluşan istisnaları yakalar, loglar ve standart hata yanıtını hazırlar
                _logger.LogError(ex, "Sistemde beklenmeyen bir hata yakalandı!");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Yanıt içerik tipini JSON olarak belirler
            context.Response.ContentType = "application/json";

            // HTTP durum kodunu 500 Internal Server Error olarak ayarlar
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Standartlaştırılmış hata yanıt modelini oluşturur
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Sunucu tarafında beklenmedik bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                Detail = exception.Message // Geliştirme ortamında hata detayını görüntülemek için kullanılır
            };

            // Yanıt nesnesini JSON formatına dönüştürüp istemciye iletir
            var json = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(json);
        }
    }
}