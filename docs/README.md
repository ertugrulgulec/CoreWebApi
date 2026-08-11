# CoreWebApi Mimari ve Kavramsal Dokümantasyon Rehberi

Bu klasör, **CoreWebApi** projesinde kullanılan temel web mimarisi kavramlarını, tasarım kalıplarını (Design Patterns), güvenlik politikalarını ve Entity Framework Core özelliklerini açıklayan kapsamlı dokümantasyon rehberini içermektedir.

Her bölümde kavramların ne olduğu, projemizde nasıl uygulandığı ve çalışma mantığını gösteren **Mermaid Akış Şemaları** yer almaktadır.

---

## Dokümantasyon İçeriği

1. [CORS (Cross-Origin Resource Sharing) Nedir?](01-cors-nedir.md)
   - Same-Origin Policy (Aynı Köken Politikası) ve Tarayıcı Güvenliği
   - Preflight (OPTIONS) istekleri
   - Projedeki `AddCors` ve `UseCors("AllowAll")` yapılandırması
   - Akış Şeması

2. [Swagger (OpenAPI) Ne İşe Yarar?](02-swagger-nedir.md)
   - İnteraktif API dokümantasyonu ve API Test Arayüzü
   - OpenAPI Spesifikasyonu ve Frontend-Backend iletişimi
   - Projedeki Swagger entegrasyonu ve konfigürasyonu
   - Akış Şeması

3. [Middleware (Ara Yazılım) Nedir ve Nasıl Çalışır?](03-middleware-nedir.md)
   - ASP.NET Core Request/Response Pipeline (İstek/Yanıt Hattı)
   - `ExceptionHandlingMiddleware` (Merkezi Hata Yakalama) detaylı incelemesi
   - `_next(context)` ve hattın işleyiş sırası
   - Akış Şeması

4. [DTO (Data Transfer Object) Nedir ve Neden Kullanıyoruz?](04-dto-nedir.md)
   - DTO tanımı ve `DTOs` klasör yapısının amacı
   - Domain Entity vs DTO ayrımı
   - Entity'leri direkt dışarı açmamanın güvenlik (Over-posting), performans ve mimari sebepleri
   - Projedeki `NewsFilterRequestDto` ve `PagedResponse` örnekleri
   - Akış Şeması

5. [Entity'lerde `[Table]` ve `[Column]` Attribute'ları Neden Kullanılır?](05-entity-attributes-table-column.md)
   - EF Core Data Annotations kullanımı
   - C# Naming Conventions (PascalCase) ile Veritabanı Naming Conventions (snake_case/PostgreSQL) eşlemesi
   - Projedeki `News.cs` entity kod analizi ve haritalama şeması
   - Dönüşüm Şeması

---

## Genel Sistem İstek ve Yanıt Akış Şeması

Aşağıdaki şemada bir istemcinin (Frontend/Swagger) projemize gönderdiği bir isteğin tüm mimari katmanlardan ve kavramlardan nasıl geçtiği özetlenmiştir:

```mermaid
sequenceDiagram
    autonumber
    actor Client as İstemci (Browser / Frontend)
    participant Cors as CORS Middleware
    participant ExceptionMw as ExceptionHandlingMiddleware
    participant Swagger as Swagger / Router
    participant Controller as Controller
    participant Service as Service Layer (DTO)
    participant Repo as Repository Layer (EF Core + Entity)
    participant DB as PostgreSQL DB

    Client->>Cors: HTTP İstek (GET / API Request)
    Cors->>ExceptionMw: Origin Kontrolü Geçti
    ExceptionMw->>Swagger: Try-Catch Bloğuna Alındı (_next)
    Swagger->>Controller: Route Eşleşti (Controller Action)
    Controller->>Service: DTO Parametreleri İletildi
    Note over Service: DTO -> Entity Dönüşümü ve İş Mantığı
    Service->>Repo: Repository Metodu Çağrıldı
    Note over Repo: [Table] ve [Column] ile Haritalanmış SQL Üretilir
    Repo->>DB: PostgreSQL Sorgusu Çalıştırılır
    DB-->>Repo: Veritabanı Sonucu
    Repo-->>Service: Entity Nesnesi
    Service-->>Controller: PagedResponse / DTO Sonucu
    Controller-->>ExceptionMw: 200 OK Response
    ExceptionMw-->>Cors: Yanıt İşlendi
    Cors-->>Client: JSON Yanıtı + CORS Başlıkları
```
