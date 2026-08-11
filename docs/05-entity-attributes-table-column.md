# Entity'lerde `[Table]` ve `[Column]` Attribute'ları Neden Kullanılır?

## 1. Tanım ve Temel Amacımız
Entity Framework Core (EF Core) ORM (Object-Relational Mapping) kullanılırken, C# sınıfları ile ilişkisel veritabanı (PostgreSQL, SQL Server vb.) tabloları arasında köprü kurulur.

**`[Table]`** ve **`[Column]`** öznitelikleri (Attributes / Data Annotations), C# tarafındaki sınıf ve özellik (property) isimlerinin veritabanındaki hangi tabloya ve sütuna karşılık geleceğini açıkça (explicit) bildirmek için kullanılır.

---

## 2. Neden Bu Attribute'lara İhtiyaç Duyulur?

### A. Adlandırma Standartları Farkı (Naming Conventions Mismatch)
- **C# Standartları (PascalCase):** C# dilinde sınıf ve property isimleri büyük harfle başlar ve her kelimenin ilk harfi büyüktür (`DomainId`, `NewsUrl`, `CreatedAt`).
- **PostgreSQL / Relational DB Standartları (snake_case veya lowercase):** PostgreSQL ve ilişkisel veritabanlarında tablo ve sütun isimleri küçük harfle ve kelime aralarında alt çizgi `_` ile yazılır (`news`, `domain_id`, `news_url`, `created_at`).

EF Core varsayılan olarak C# property ismini olduğu gibi SQL sorgusuna yansıtır (`SELECT "DomainId" FROM "News"`). Ancak veritabanınızda sütun adı `domain_id` ise PostgreSQL şu hatayı verir:
> **Hata Örneği:** `NpgsqlException: 42703: column "DomainId" does not exist`

### B. Mevcut Veritabanına Uyum (Database-First / Legacy DB Support)
Veritabanı tablosu C# kodundan önce var olabilir ve sütun isimleri `news_date`, `url_id` şeklinde tanımlanmış olabilir. C# tarafında C# standartlarına uygun temiz kod yazıp veritabanındaki isimlerle birebir eşleştirmek için bu öznitelikler kullanılır.

---

## 3. Projemizdeki `News.cs` Entity İncelemesi

Projemizde `CoreWebApi.Domain/Entities/News.cs` dosyasındaki kod yapısı:

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreWebApi.Domain.Entities
{
    [Table("news")] // Veritabanındaki tablo adının "news" olduğunu belirtir
    public class News
    {
        [Key] // Tablonun birincil anahtarı (Primary Key) olduğunu belirtir
        [Column("id")]
        public int Id { get; set; }

        [Column("domain_id")]
        public int DomainId { get; set; }

        [Column("url_id")]
        public int UrlId { get; set; }

        [Column("title")]
        public string Title { get; set; } = string.Empty;

        [Column("spot")]
        public string? Spot { get; set; }

        [Column("content")]
        public string? Content { get; set; }

        [Column("news_url")]
        public string NewsUrl { get; set; } = string.Empty;

        [Column("news_date")]
        public DateTime NewsDate { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
```

---

## 4. C# - PostgreSQL Eşleşme Tablosu

| C# Entity Özelliği (PascalCase) | Data Annotation | PostgreSQL Veritabanı Sütunu (snake_case) |
| :--- | :--- | :--- |
| `class News` | `[Table("news")]` | Tablo: `news` |
| `public int Id` | `[Key], [Column("id")]` | Sütun: `id` (Primary Key) |
| `public int DomainId` | `[Column("domain_id")]` | Sütun: `domain_id` |
| `public int UrlId` | `[Column("url_id")]` | Sütun: `url_id` |
| `public string NewsUrl` | `[Column("news_url")]` | Sütun: `news_url` |
| `public DateTime NewsDate` | `[Column("news_date")]` | Sütun: `news_date` |
| `public DateTime CreatedAt` | `[Column("created_at")]` | Sütun: `created_at` |

---

## 5. Dönüşüm ve Sorgu Oluşum Şeması

```mermaid
flowchart TD
    subgraph CSharpDomain [C# Nesne Modeli]
        EntityClass["News Sınıfı\nNewsUrl = 'https://site.com/haber-1'\nCreatedAt = DateTime.UtcNow"]
    end

    subgraph EFCoreEngine [EF Core SQL Jeneratörü]
        Mapper["[Table('news')]\n[Column('news_url')]\n[Column('created_at')]\nÖzniteliklerini Okur"]
    end

    subgraph DatabaseLayer [PostgreSQL Veritabanı]
        GeneratedSQL["Oluşturulan SQL Sorgusu:\nSELECT id, news_url, created_at\nFROM news\nWHERE domain_id = @p0"]
    end

    EntityClass --> Mapper
    Mapper --> GeneratedSQL
```
