# CoreWebApi - Mimari Dokümantasyon Rehberi

Bu klasör, **CoreWebApi** projesine ait teknik mimari, tasarım kalıpları ve çalışma prensiplerini içeren ayrıntılı dokümanları barındırır.

## Doküman İndeksi

1.  [Çalışma Şeması ve Detaylı Mimari Dokümanı](file:///c:/Projeler/CoreWebApi/docs/CALISMA_SEMASI.md)
   - **Onion Architecture** katman yapısı (`Domain`, `Application`, `Infrastructure`, `Api`)
   - **Interface (Arayüz)** kavramı, gerçek hayat örnekleri ve kullanım sebepleri
   - **Dependency Injection (DI)** ve IoC Container yaşam döngüleri (`Scoped`, `Transient`, `Singleton`)
   - **Repository Pattern** ve **Service Katmanı** farkları
   - **Request Lifecycle (İstek Akışı)** adımları ve **Mermaid Sequence Diagram**
   - Proje dizin ağacı ve katman sorumlulukları

## Hızlı Başlangıç & Çalıştırma

Projeyi derlemek ve çalıştırmak için root dizinde aşağıdaki komutları kullanabilirsiniz:

```bash
# Projeyi derleme
dotnet build

# API projesini çalıştırma
dotnet run --project CoreWebApi.Api
```

Çalıştıktan sonra Swagger arayüzüne `https://localhost:7198/swagger` veya `http://localhost:5253/swagger` adresinden erişebilirsiniz.
