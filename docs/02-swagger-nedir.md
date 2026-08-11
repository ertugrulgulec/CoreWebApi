# Swagger (OpenAPI) Ne İşe Yarar?

## 1. Tanım ve Temel Amacımız
**Swagger (güncel adıyla OpenAPI Spesifikasyonu)**, RESTful Web API'lerinin tasarımını, yapısını, uç noktalarını (endpoints), istek/yanıt şemalarını insan tarafından okunabilir ve etkileşimli bir görsel arayüzde sunan ve otomatik dokümantasyon üreten bir araç setidir.

---

## 2. Swagger Ne İşe Yarar ve Neden Kullanırız?

1. **Canlı ve Etkileşimli Dokümantasyon:** API'de hangi endpoint'ler var (`GET /api/News`, `POST /api/News`), hangi parametreleri alıyor, dönüş tipleri nelerdir gibi sorulara anında yanıt verir.
2. **Postman Olmadan API Test İmkânı:** Postman veya cURL gibi harici araçlara ihtiyaç duymadan doğrudan tarayıcı üzerinden `Try it out` butonuna basarak istek atıp yanıtları görüntüleyebilirsiniz.
3. **Frontend - Backend Sözleşmesi (Contract):** Frontend geliştiricileri backend kodunu okumak zorunda kalmadan Swagger arayüzüne bakarak API'nin kabul ettiği DTO yapılarını ve yanıt formatlarını görür.
4. **İstemci Kodu Üretimi (Client Generation):** Swagger OpenAPI JSON/YAML şemasını kullanarak TypeScript, C#, Java gibi dillerde otomatik API istemci kodları üretilebilir.

---

## 3. Projemizdeki Swagger Entegrasyonu

Projemizde `CoreWebApi.Api/Program.cs` dosyası içinde Swagger şu şekilde yapılandırılmıştır:

```csharp
// 1. Controller ve API Explorer Destekleri Kaydediliyor
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Endpoint tanımlarını keşfeder
builder.Services.AddSwaggerGen();            // Swagger doküman oluşturucuyu ekler

var app = builder.Build();

// 2. Sadece Geliştirme (Development) Ortamında Swagger'ı Etkinleştiriyoruz
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();   // /swagger/v1/swagger.json endpoint'ini yayınlar
    app.UseSwaggerUI(); // Görsel arayüzü (/swagger) açar
}
```

### Kodların Görevleri:
- **`AddEndpointsApiExplorer()`**: Projedeki tüm Controller ve Action metotlarını tarayarak rotaları (route), HTTP fiillerini (`GET`, `POST` vb.) ve parametreleri tespit eder.
- **`AddSwaggerGen()`**: Tespit edilen API bilgilerinden OpenAPI standartlarına uygun `swagger.json` üretir.
- **`UseSwagger()`**: Üretilen JSON dokümanını HTTP sunucusu üzerinden dışarı sunar.
- **`UseSwaggerUI()`**: Kullanıcıların browser'dan `/swagger` adresine girdiğinde karşılaştığı yeşil/mavi/sarı renkli etkileşimli arayüzü sunar.

---

## 4. Swagger Çalışma Akış Şeması

```mermaid
flowchart TD
    A[Geliştirici / Tester] -->|1. Browser'dan /swagger Adresine Gider| B[Swagger UI (HTML/JS)]
    B -->|2. İstek: /swagger/v1/swagger.json| C[ASP.NET Core OpenApi Engine]
    C -->|3. Reflection ile Controller & DTO'ları Taranır| D[NewsController / DTOs / Entities]
    D -->|4. JSON Şeması Oluşturulur| C
    C -->|5. swagger.json Dönülür| B
    B -->|6. Arayüz Ekrana Çizilir| A
    
    A -->|7. Try it out -> Execute ile Test İstegi Atar| E[API Endpoint /api/News]
    E -->|8. API Cevabı ve HTTP Status Code| B
```
