# DTO (Data Transfer Object) Nedir ve Neden Kullanıyoruz?

## 1. Tanım ve Temel Kavram
**DTO (Data Transfer Object / Veri Taşıma Nesnesi)**, katmanlar arasında (örneğin Frontend ile Backend veya Controller ile Service katmanı arasında) veri taşımak için kullanılan, içerisinde herhangi bir iş mantığı (business logic) barındırmayan saf veri yapılarıdır (POCO - Plain Old C# Object).

Projemizde `CoreWebApi.Application` katmanı içerisinde **`DTOs`** isimli bir klasör oluşturulmuştur. Bu ismin verilme sebebi, projedeki tüm istek (Request) ve yanıt (Response) veri modellerini tek bir standart klasör altında toplayarak temiz mimari (Clean Architecture) ve Separation of Concerns (Sorumlulukların Ayrılması) prensibini uygulamaktır.

---

## 2. Entity (Veritabanı Nesnesi) ile DTO Arasındaki Farklar

| Özellik | Domain Entity (`News.cs`) | DTO (`NewsFilterRequestDto.cs`) |
| :--- | :--- | :--- |
| **Amacı** | Veritabanındaki tabloyu ve veri ilişkilerini birebir temsil eder. | Katmanlar arasında taşınacak veriyi şekillendirir. |
| **Konumu** | `CoreWebApi.Domain/Entities` | `CoreWebApi.Application/DTOs` |
| **Bağımlılık** | EF Core, `[Table]`, `[Column]` gibi DB özniteliklerini taşır. | Tamamen bağımsız, sadece taşınacak alanları içerir. |
| **Güvenlik** | Dış dünyaya / API istemcisine **asla direkt açılmamalıdır.** | API istemcisine açık olan güvenli sözleşmedir. |

---

## 3. Veritabanı Entity'lerini Neden Direkt Dışarı Açmamalıyız?

Bir API'de veritabanı entity'lerini doğrudan Controller'dan istemciye dönmek veya istemciden entity kabul etmek çok ciddi mimari ve güvenlik problemlerine yol açar:

### A. Aşırı Veri Gönderimi (Over-Posting / Mass Assignment Güvenlik Açığı)
Örneğin `User` entity'sinde `IsAdmin`, `PasswordHash`, `ResetToken` gibi alanlar olabilir. İstemciden direkt `User` entity kabul ederseniz, kötü niyetli bir kullanıcı istek body'sine `"IsAdmin": true` ekleyerek kendisini yönetici yapabilir. DTO kullanarak sadece güncellenmesine izin verilen alanları alırız.

### B. Performans ve Ağ Trafiği
Bir haber listesi çekerken detay içeriği (`Content` alanı uzun metin olabilir) ihtiyacımız yoksa, DTO ile sadece `Id`, `Title`, `Spot`, `NewsDate` göndererek ağ trafiğini önemli ölçüde azaltabiliriz.

### C. Dairesel Referans (Circular Reference) Hataları
Entity Framework ilişkilerinde (örneğin `Category -> Products -> Category`) entity'ler birbirine bağlıdır. Bunlar JSON'a çevrilirken sonsuz döngüye (`JsonException: Self referencing loop detected`) girer ve uygulama çöker.

### D. Sayfalama ve Filtreleme İhtiyaçları
Veritabanı tablosunda `Page`, `PageSize`, `SearchTerm`, `IsDescending` gibi alanlar yoktur. Bu tür arama/filtreleme kriterlerini taşımak için özelleştirilmiş DTO'lara ihtiyaç duyulur.

---

## 4. Projemizdeki DTO Örnekleri

### 1. `NewsFilterRequestDto.cs` (İstek DTO'su)
İstemciden filtreleme ve sayfalama parametrelerini almak için kullanılır:

```csharp
namespace CoreWebApi.Application.DTOs
{
    public class NewsFilterRequestDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public int? DomainId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsDescending { get; set; } = true;
    }
}
```

### 2. `PagedResponse.cs` (Yanıt DTO'su)
Gelen veriyi toplam sayfa sayısı, toplam kayıt sayısı ile sarmalayarak standart bir yapıda sunar:

```csharp
namespace CoreWebApi.Application.DTOs
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
```

---

## 5. DTO Akış Şeması

```mermaid
flowchart LR
    subgraph ClientLayer [Frontend / API İstemcisi]
        RequestData["JSON Request\n{ Page: 1, SearchTerm: 'Ekonomi' }"]
        ResponseData["JSON Response\n{ TotalCount: 150, Items: [...] }"]
    end

    subgraph ApiLayer [Controller & DTO]
        FilterDto["NewsFilterRequestDto\n(Girdi Filtre Modeli)"]
        PagedDto["PagedResponse<NewsDto>\n(Çıktı Yanıt Modeli)"]
    end

    subgraph ServiceLayer [Service & Mapper]
        ServiceLogic["NewsService\nFiltreleme & Mapping Mantığı"]
    end

    subgraph DomainLayer [Domain & Database]
        NewsEntity["News Entity\n(Veritabanı Tablosu)"]
        PostgresDb[("PostgreSQL")]
    end

    RequestData --> FilterDto
    FilterDto --> ServiceLogic
    ServiceLogic -->|LINQ Query| NewsEntity
    NewsEntity <--> PostgresDb
    NewsEntity -->|Entity -> DTO Mapping| PagedDto
    PagedDto --> ResponseData
```
