# Middleware (Ara Yazılım) Nedir ve Nasıl Çalışır?

## 1. Tanım ve Temel Mantık
**Middleware (Ara Yazılım)**, bir HTTP isteği (Request) sunucuya ulaştığında başlayıp yanıt (Response) istemciye dönene kadar geçen süreçte araya giren, isteği işleyen, değiştiren, denetleyen veya yanıtı şekillendiren bağımsız kod bileşenleridir.

ASP.NET Core'da middleware'ler bir **Pipeline (Boru Hattı / İstek Hattı)** şeklinde arka arkaya dizilir.

---

## 2. Request / Response Pipeline Mantığı
HTTP isteği sunucuya geldiğinde middleware zincirinde sırayla ilerler:
1. **İleri Yön (Request Yolu):** İstek, 1. Middleware -> 2. Middleware -> 3. Middleware şeklinde Controller'a doğru ilerler.
2. **Geri Yön (Response Yolu):** Controller işlemi bitirdiğinde yanıt tam ters sırayla 3. Middleware -> 2. Middleware -> 1. Middleware üzerinden geçer ve istemciye ulaşır.

> **Kısa Devre (Short-Circuiting):** Eğer bir Middleware isteği bir sonraki adıma geçirmeden yanıt dönerse (örneğin Yetkisiz Erişim - 401 Unauthorized veya CORS Engeli), boru hattı kısa devre yapar ve sonraki middleware'ler çalışmaz.

---

## 3. Projemizdeki `ExceptionHandlingMiddleware` İncelemesi

Projemizde `CoreWebApi.Api/Middlewares/ExceptionHandlingMiddleware.cs` dosyasında yazılan merkezi hata yakalayıcı sınıf incelenirse:

```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next; // Bir sonraki middleware'i temsil eder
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
            // 1. İstek sorunsuzsa bir sonraki adıma (diğer middleware veya controller'a) geçmesini sağla
            await _next(context);
        }
        catch (Exception ex)
        {
            // 2. Projenin herhangi bir yerinde beklenmeyen bir hata oluşursa buraya düşer
            _logger.LogError(ex, "Sistemde beklenmeyen bir hata yakalandı!");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = "Sunucu tarafında beklenmedik bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
            Detail = exception.Message
        };

        var json = JsonSerializer.Serialize(response);
        return context.Response.WriteAsync(json);
    }
}
```

### Kritik Noktalar ve Soruların Cevapları:

#### A. Neden `Program.cs` Dosyasının En Üstüne Koyduk?
`Program.cs` içindeki sıralama:
```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>(); // <-- En üste eklenmiştir
if (app.Environment.IsDevelopment()) { app.UseSwagger(); }
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
```
- Middleware'ler **`try-catch`** mantığıyla sarmalama yapar. `ExceptionHandlingMiddleware` en üste konulduğunda, kendisinden sonra çalışan `Cors`, `Authorization`, `Controllers`, `Services`, `Repositories` ve `Database` katmanlarının **hepsini** `try` bloğu içine almış olur.
- Eğer aşağıda bir yere koysaydık, üstteki middleware'lerde oluşacak bir hatayı yakalayamazdı.

#### B. `_next(context)` Nedir?
- `RequestDelegate _next`, boru hattındaki bir sonraki middleware halkasını temsil eder. 
- `await _next(context);` denildiğinde kontrol bir sonraki middleware'e devredilir.

#### C. `try-catch` Bloğu Neden Önemli?
- Kodda bir `NullReferenceException` veya `NpgsqlException` (veritabanı hatası) oluştuğunda, uygulamanın çökmesini önler.
- Kullanıcıya karmaşık bir sunucu hatası veya hassas kod detayları (Stack Trace) yerine standart, temiz bir JSON yanıtı döndürür.

---

## 4. Middleware Pipeline ve Hata Yakalama Akış Şeması

```mermaid
sequenceDiagram
    autonumber
    actor Client as İstemci
    participant Mw1 as ExceptionHandlingMiddleware (Try-Catch)
    participant Mw2 as CorsMiddleware
    participant Mw3 as AuthorizationMiddleware
    participant Ctrl as NewsController
    participant Service as NewsService (Hata Fırlatan Yerin Temsili)

    Client->>Mw1: HTTP İstek
    Note over Mw1: try { await _next(context); }
    Mw1->>Mw2: _next(context) Çağrıldı
    Mw2->>Mw3: _next(context) Çağrıldı
    Mw3->>Ctrl: Controller Action Çalıştırıldı
    Ctrl->>Service: Servis Metodu Çalıştırıldı
    
    rect rgb(255, 230, 230)
        Note over Service: Hata Oluştu (Exception Fırlatıldı)
        Service--xCtrl: Exception fırlatır
        Ctrl--xMw3: Exception yukarı tırmanır
        Mw3--xMw2: Exception yukarı tırmanır
        Mw2--xMw1: Exception en dıştaki Catch'e düşer
    end

    Note over Mw1: catch (Exception ex) çalıştı\nHata Loglandı (ILogger)\nJSON Response Oluşturuldu (500)
    Mw1-->>Client: 500 Internal Server Error (JSON Yanıtı)
```
