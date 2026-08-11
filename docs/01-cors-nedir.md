# CORS (Cross-Origin Resource Sharing) Nedir?

## 1. Tanım ve Temel Mantık
**CORS (Çapraz Kökenli Kaynak Paylaşımı)**, web tarayıcılarının güvenlik nedeniyle uyguladığı **Same-Origin Policy (Aynı Köken Politikası)** kısıtlamasını esneterek, bir etki alanında (origin) çalışan web uygulamasının başka bir etki alanındaki kaynaklara (API'lere) güvenli bir şekilde erişmesini sağlayan HTTP header (başlık) tabanlı bir güvenlik mekanizmasıdır.

### Köken (Origin) Nedir?
Bir kaynağın kökeni 3 unsurun birleşiminden oluşur:
1. **Protokol (Scheme):** `http://` veya `https://`
2. **Alan Adı (Domain):** `localhost`, `example.com`, `api.mysite.com`
3. **Port:** `:5000`, `:3000`, `:8080`

> **Örnek:**  
> Front-end uygulamanız `http://localhost:3000` portunda çalışıyorsa ve Back-end API'niz `https://localhost:7001` portundaysa, portlar ve protokoller farklı olduğu için bunlar **farklı iki köken (Cross-Origin)** kabul edilir.

---

## 2. Neden CORS Kullanılır?
Tarayıcılar, varsayılan olarak kötü amaçlı sitelerin kullanıcının oturum açtığı başka sitelere habersizce istek atmasını önlemek için Same-Origin Policy uygular. 

Ancak modern web mimarilerinde Frontend (React, Vue, Angular) ile Backend (ASP.NET Core Web API) genellikle farklı sunucularda veya portlarda barındırılır. Tarayıcının API isteklerini engellememesi için sunucunun **"Ben bu origin'den gelen istekleri kabul ediyorum"** şeklinde izin vermesi gerekir.

---

## 3. Preflight (Ön Kontrol) İstekleri
Tarayıcı, sunucuya `POST`, `PUT`, `DELETE` veya özel başlıklar (Authorization vb.) içeren bir istek göndermeden önce otomatik olarak bir **`OPTIONS`** isteği atar. Buna **Preflight Request** denir.

Sunucu bu `OPTIONS` isteğine onay verirse, tarayıcı asıl HTTP isteğini gönderir.

---

## 4. Projemizdeki CORS Yapılandırması

Projemizde `CoreWebApi.Api/Program.cs` içerisinde CORS politikası şu şekilde tanımlanmıştır:

```csharp
// 1. CORS Servis Kaydı (Program.cs)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()    // Herhangi bir etki alanından gelen isteğe izin ver
              .AllowAnyMethod()    // GET, POST, PUT, DELETE vb. tüm metotlara izin ver
              .AllowAnyHeader();   // Tüm HTTP başlıklarına izin ver
    });
});

// 2. CORS Middleware'inin Devreye Alınması
app.UseCors("AllowAll");
```

### Parametre İncelemeleri:
- **`AllowAnyOrigin()`**: `http://localhost:3000`, `https://myfrontend.com` vb. fark etmeksizin tüm istemcilere izin verir. (Geliştirme ortamında pratiklik sağlar; canlı ortamda belirli domainlerle sınırlandırılması tavsiye edilir).
- **`AllowAnyMethod()`**: İstemcinin tüm HTTP fiillerini (`GET`, `POST`, `PUT`, `DELETE`, `PATCH`) kullanabilmesini sağlar.
- **`AllowAnyHeader()`**: `Content-Type`, `Authorization`, `Accept` gibi tüm istek başlıklarını kabul eder.

---

## 5. CORS Çalışma Akış Şeması

```mermaid
flowchart TD
    A[Tarayıcı / Frontend Client] -->|1. İstenen Adres: http://localhost:3000\nAPI Adresi: https://localhost:7001| B{Farklı Origin mi?}
    B -- Hayır (Aynı Origin) --> C[Direkt İsteği Gönder]
    B -- Evet (Cross-Origin) --> D[Tarayıcı Preflight OPTIONS İsteği Hazırlar]
    
    D -->|2. OPTIONS /api/news\nAccess-Control-Request-Method: GET| E[ASP.NET Core API CORS Middleware]
    
    E --> F{Program.cs Politikası Onaylıyor mu?}
    F -- İzin Yok (403 Forbidden) --> G[Tarayıcı CORS Hatası Verir\nConsole: Blocked by CORS policy]
    F -- İzin Var (AllowAll) --> H[200 OK + CORS Headers Dönülür\nAccess-Control-Allow-Origin: *]
    
    H --> I[Tarayıcı Asıl GET /api/news İsteğini Gönderir]
    I --> J[API Yanıtı Alınır ve Ekranda Gösterilir]
```
