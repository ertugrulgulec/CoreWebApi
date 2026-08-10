# CoreWebApi - Mimari Yapı ve Çalışma Şeması Dokümantasyonu

Bu doküman, **CoreWebApi** projesinin mimari yapısını, katmanların sorumluluklarını, yazılım geliştirme prensiplerini (**Interface**, **Dependency Injection**, **Repository Pattern**, **Service Layer**) ve bir HTTP isteğinin veritabanına ulaşıp yanıt olarak geri dönmesine kadar geçen **tüm çalışma şemasını (Request Lifecycle)** en ayrıntılı şekilde açıklamaktadır.

---

## 1. Mimarı Genel Bakış (Onion / Clean Architecture)

Projemiz, modern kurumsal yazılım mimarilerinde kabul gören **Onion (Soğan) / Clean Architecture** prensiplerine uygun olarak 4 temel katmana ayrılmıştır:

```
[ CoreWebApi.Api ] (HTTP / Controllers / Swagger / Program.cs)
       │
       ▼
[ CoreWebApi.Infrastructure ] (EF Core / DbContext / Repositories)
       │
       ▼
[ CoreWebApi.Application ] (Interfaces / Services / DTOs)
       │
       ▼
[ CoreWebApi.Domain ] (Entities / Enums - Bağımsız Çekirdek)
```

### Katman Sorumlulukları

1. **`CoreWebApi.Domain` (Çekirdek Katmanı)**
   - Uygulamanın veritabanı ve iş dünyasındaki temel varlıklarını (Entities) ve sabitlerini barındırır.
   - **En önemli özelliği**: Başka hiçbir projeye veya kütüphaneye bağımlılığı yoktur. Tamamen saf (Pure) C# kodlarından oluşur.
   - Örnek: `Product.cs` (`Id`, `Name`, `Price`, `Stock`, `CreatedDate`).

2. **`CoreWebApi.Application` (Uygulama Mantığı Katmanı)**
   - İş kurallarını (Business Logic) ve servis/repository arayüzlerini (Interfaces) içerir.
   - Veritabanı veya web sunucusu teknolojilerine doğrudan bağımlı değildir.
   - Sadece `Domain` katmanına bağımlıdır.
   - Örnek: `IProductRepository`, `IProductService`, `ProductService`, `IHealthService`, `HealthService`.

3. **`CoreWebApi.Infrastructure` (Altyapı ve Veri Katmanı)**
   - Veritabanı erişimini, Entity Framework Core yapılandırmalarını ve `AppDbContext` tanımını içerir.
   - `Application` katmanında tanımlanan `IProductRepository` sözleşmesini somutlaştıran `ProductRepository` sınıfı burada yer alır.
   - Sadece `Domain` ve `Application` katmanlarına bağımlıdır.

4. **`CoreWebApi.Api` (Sunum ve Giriş Katmanı)**
   - Dış dünyadan (İstemci, Frontend, Swagger, Postman vb.) gelen HTTP isteklerini karşılar ve yanıt döner.
   - `Program.cs` dosyası ile uygulamanın bağımlılık haritasını (Dependency Injection Container) yönetir.
   - `Controllers/` klasörü altındaki endpoint'ler aracılığıyla istekleri `Application` katmanına aktarır.

---

## 2. Temel Yazılım Kavramları ve Prensipleri (Detaylı Anlatım)

### 2.1. Interface (Arayüz) Nedir? Neden Kullanılır?

#### Tanım:
C# dilinde **Interface (Arayüz)**, bir sınıfın yapmayı taahhüt ettiği metodların ve özelliklerin **imzalarını (şablonunu / sözleşmesini)** belirleyen yapıdır. Interface içerisinde metodların gövdesi (kod bloğu `{ }`) bulunmaz; sadece ne yapılacağı tanımlanır, nasıl yapılacağı tanımlanmaz.

#### Gerçek Hayat Benzetmeleri:
1. **Elektrik Prizi ve Fiş (Priz Sözleşmesi)**:
   - Duvardaki elektrik prizi bir `IPlug` interface'idir. Priz der ki: *"Bana 2 uçlu fiş takarsan sana 220V elektrik veririm."*
   - Telefon şarj aleti, televizyon veya süpürge bu interface'i uygular (implement eder). Priz, arkasında hangi cihazın çalıştığını bilmek zorunda değildir.
2. **Araba Pedalları (Sürüş Sözleşmesi)**:
   - Aracın gaz ve fren pedalları bir interface'dir. Araba ister benzinli, ister dizel, ister %100 elektrikli olsun, sürücü gaza bastığında araç hızlanır. Sürücü (Controller) motorun iç çalışmasını (Infrastructure) bilmeden pedalla (Interface) etkileşime girer.

#### Kod Üzerinde Gösterimi:

```csharp
// Sözleşme (Interface) - Application Katmanı
public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    Product? GetProductById(int id);
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
}
```

```csharp
// Sözleşmeyi Gerçekleştiren Sınıf (Implementation) - Application Katmanı
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository; // Doğrudan somut sınıfa değil, Interface'e bağlanır!
    }
    
    // Metodların gerçek kodları burada yazılır...
}
```

#### Neden Doğrudan Sınıf Yerine Interface Kullanıyoruz?
1. **Gevşek Bağlılık (Loose Coupling)**: `ProductsController` sınıfı veritabanına nasıl ulaşıldığını veya hangi somut sınıfın çalıştığını bilmez. Sadece `IProductService` sözleşmesini bilir.
2. **Test Edilebilirlik (Unit Testing & Mocking)**: Gerçek veritabanına bağlanmadan sahte (Mock) test nesneleri oluşturarak servisleri ve controller'ları saniyeler içinde test edebiliriz.
3. **Değişime Açıklık (Open/Closed Principle - SOLID)**: Yarın veritabanı teknolojisini SQL Server'dan PostgreSQL'e veya MongoDB'ye geçirdiğimizde Controller kollarımıza dokunmadan sadece yeni bir Repository sınıfı yazıp DI konteynerine bağlamamız yeterlidir.

---

### 2.2. Dependency Injection (DI) ve IoC Container

#### Dependency Injection (Bağımlılık Enjeksiyonu) Nedir?
Bir sınıfın ihtiyaç duyduğu nesneleri kendi içerisinde `new ProductRepository()` diyerek oluşturması yerine, bu bağımlılıkların dışarıdan (özellikle constructor / yapıcı metod üzerinden) sınıfa verilmesi tekniğidir.

#### `Program.cs` İçerisindeki DI Kayıtları:

```csharp
// Bağımlılıkların sisteme tanıtılması (IoC Container)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IHealthService, HealthService>();
```

#### Bağımlılık Yaşam Döngüleri (Lifetimes):
1. **`AddScoped` (Önerilen & Kullanılan)**:
   - Gelen her **HTTP İsteği (Request)** için tek bir nesne örneği (instance) oluşturulur.
   - İstek tamamlanıp yanıt (Response) dönüldüğünde nesne bellekten temizlenir.
   - Veritabanı işlemleri (`DbContext`, `Repository`, `Service`) için standart tercihtir.
2. **`AddTransient`**:
   - İhtiyaç duyulan **her yerde ve her çağrıda** sıfırdan yeni bir nesne oluşturulur.
   - Kısa ömürlü, durum tutmayan (stateless) yardımcı servisler için uygundur.
3. **`AddSingleton`**:
   - Uygulama ilk çalıştığında **sadece 1 kere** üretilir ve uygulama kapanana kadar tüm isteklerde aynı nesne kullanılır.
   - Önbellekleme (Caching) ve loglama servisleri için kullanılır.

---

### 2.3. Repository Pattern ve Service Katmanı Farkı

| Katman | Tanım | Görevi |
| :--- | :--- | :--- |
| **Repository Pattern** | Veri Erişim Katmanı (`Infrastructure`) | Veritabanından veri çekme, ekleme, güncelleme ve silme (CRUD) SQL/EF Core komutlarını yönetir. İş kuralı barındırmaz. |
| **Service Layer** | İş Mantığı Katmanı (`Application`) | Veri doğrulama (validation), hesaplamalar, güvenlik denetimleri ve iş kurallarını yürütür. Repository ile Controller arasında köprüdür. |
| **Controller** | Sunum Katmanı (`Api`) | HTTP isteklerini kabul eder, parametreleri alır, Servis metodunu çağırır ve HTTP yanıt kodu (200 OK, 404 Not Found vb.) döner. |

---

## 3. Adım Adım Çalışma Şeması (Request Lifecycle)

İstemciden (Postman / Browser / Swagger) gönderilen bir isteğin sistem içinde izlediği adımlar aşağıda şematize edilmiştir.

### 3.1. Akış Diyagramı (Mermaid)

```mermaid
sequenceDiagram
    autonumber
    actor Client as İstemci (Browser/Swagger)
    participant Controller as ProductsController (API)
    participant Service as ProductService (Application)
    participant Repo as ProductRepository (Infrastructure)
    participant DB as SQL Server Veritabanı

    Client->>Controller: GET /api/products/1 (HTTP İsteği)
    Note over Controller: IoC Container, IProductService'i<br/>ProductService olarak çözümler.
    Controller->>Service: GetProductById(1)
    Note over Service: İş Kuralları Kontrol Edilir<br/>(Id > 0 mı?, Yetki var mı?)
    Service->>Repo: GetById(1)
    Repo->>DB: SELECT * FROM Products WHERE Id = 1 (EF Core)
    DB-->>Repo: Product Verisi (SQL Result)
    Repo-->>Service: Product Nesnesi
    Service-->>Controller: Product Nesnesi
    alt Ürün Bulundu
        Controller-->>Client: HTTP 200 OK + JSON Verisi
    else Ürün Bulunamadı
        Controller-->>Client: HTTP 404 Not Found ("Ürün bulunamadı.")
    end
```

---

### 3.2. Detaylı Metin Bazlı İstek Adımları (Örnek: `GET /api/products/1`)

1. **Adım 1: HTTP İsteğinin Alınması (`Api` Katmanı)**
   - İstemci `https://localhost:7198/api/products/1` adresine `GET` isteği atar.
   - ASP.NET Core Middleware ve Routing mekanizması isteği `ProductsController.cs` sınıfının `GetById(int id)` metoduna yönlendirir.

2. **Adım 2: Bağımlılıkların Çözümlenmesi (Dependency Injection)**
   - ASP.NET Core runtime, `ProductsController` oluşturulurken constructor'da beklenen `IProductService` bağımlılığını fark eder.
   - `Program.cs` dosyasındaki `builder.Services.AddScoped<IProductService, ProductService>()` kaydına bakarak bir `ProductService` örneği enjekte eder.

3. **Adım 3: İş Katmanına Geçiş (`Application` Katmanı)**
   - `ProductsController`, `_productService.GetProductById(1)` metodunu tetikler.
   - `ProductService`, gerekirse iş kurallarını denetler (örneğin ID'nin geçerli olup olmadığını).

4. **Adım 4: Veri Erişim Katmanına Geçiş (`Infrastructure` Katmanı)**
   - `ProductService`, constructor üzerinden enjekte edilen `IProductRepository` şablonunun `GetById(1)` metodunu çağırır.
   - `ProductRepository`, Entity Framework Core'un `_context.Products.Find(id)` komutunu çalıştırır.

5. **Adım 5: Veritabanı Sorgusu ve Yanıt (SQL Server)**
   - EF Core, C# sorgusunu SQL diline çevirir (`SELECT TOP(1) ... FROM Products WHERE Id = 1`).
   - SQL Server veriyi bulup C# `Product` nesnesine (Entity) dönüştürerek geri sunar.

6. **Adım 6: HTTP Yanıtının Dönüşü (HTTP Response)**
   - Veri katman katman yukarı taşınır: `SQL` -> `ProductRepository` -> `ProductService` -> `ProductsController`.
   - `ProductsController` gelen nesneyi kontrol eder:
     - Ürün var ise: `HTTP 200 OK` ve JSON formatında ürün bilgisi döner.
     - Ürün yok ise (`null` ise): `HTTP 404 Not Found` durumu ile `"Ürün bulunamadı."` mesajı döner.

---

## 4. Projedeki Tüm Sınıflar ve Dosya Ağacı

```text
CoreWebApi/
├── docs/
│   └── CALISMA_SEMASI.md                 <-- [Bu Doküman]
│
├── CoreWebApi.Domain/                    <-- Çekirdek (En Alt Katman - Bağımsız)
│   ├── Entities/
│   │   └── Product.cs                    <-- Veritabanı Varlık Modeli
│   └── Enums/                            <-- Sabit Değerler (İleride Eklenecek)
│
├── CoreWebApi.Application/               <-- İş Mantığı & Sözleşmeler
│   ├── Interfaces/
│   │   ├── IProductRepository.cs         <-- Veri Erişim Sözleşmesi
│   │   └── IProductService.cs            <-- İş Servisi Sözleşmesi
│   ├── Services/
│   │   ├── ProductService.cs             <-- Ürün İş Servisi Gerçekleştirmesi
│   │   ├── Interfaces/
│   │   │   └── IHealthService.cs         <-- Sağlık Kontrolü Sözleşmesi
│   │   └── Implementations/
│   │       └── HealthService.cs          <-- Sağlık Kontrolü Gerçekleştirmesi
│   └── DTOs/                             <-- Veri Transfer Nesneleri
│
├── CoreWebApi.Infrastructure/            <-- Veritabanı & EF Core
│   ├── Data/
│   │   └── AppDbContext.cs               <-- Entity Framework DbContext
│   ├── Repositories/
│   │   └── ProductRepository.cs          <-- SQL Veri Erişim Gerçekleştirmesi
│   └── Migrations/                       <-- Veritabanı Tablo Değişim Geçmişi
│
└── CoreWebApi.Api/                       <-- Web API Giriş Katmanı
    ├── Controllers/
    │   ├── ProductsController.cs         <-- /api/products Endpoint'leri
    │   └── HealthController.cs           <-- /api/health Endpoint'leri
    ├── Program.cs                        <-- DI Container & Middleware Yapılandırması
    └── appsettings.json                 <-- Bağlantı Cümleleri (Connection Strings)
```

---

## 5. Özet

Bu mimari sayesinde:
- **Kod Karmaşası Önlenmiştir**: Her sınıfın tek bir sorumluluğu vardır (**Single Responsibility Principle**).
- **Esneklik Sağlanmıştır**: Katmanlar birbiriyle somut sınıflarla değil, **Interface (Arayüz)** sözleşmeleriyle haberleşir.
- **Bakım ve Test Kolaylaşmıştır**: Veritabanı değişse bile API ve İş katmanları etkilenmez.
