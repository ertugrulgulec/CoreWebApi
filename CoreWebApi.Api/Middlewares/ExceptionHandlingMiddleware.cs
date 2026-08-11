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
                // İstek sorunsuzsa bir sonraki adıma (controller'a vb.) geçmesini sağla
                await _next(context);
            }
            catch (Exception ex)
            {
                // Bir hata patlarsa kodu durdur, hatayı logla ve özel metodumuza gönder
                _logger.LogError(ex, "Sistemde beklenmeyen bir hata yakalandı!");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // İstemciye (Frontend) döneceğimiz veri tipini JSON olarak ayarlıyoruz
            context.Response.ContentType = "application/json";

            // Hata kodunu 500 (Internal Server Error) olarak belirliyoruz
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // Dışarıya fırlatacağımız o temiz standart şablon
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Sunucu tarafında beklenmedik bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                Detail = exception.Message // Geliştirme ortamında hatayı görmek için (Canlıya çıkarken bu satır kaldırılabilir)
            };

            // Nesnemizi JSON'a çevirip dışarıya yolluyoruz
            var json = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(json);
        }
    }
}