using System;
using System.Collections.Generic;
using System.Text;

namespace CoreWebApi.Application.DTOs
{
    public class NewsFilterRequestDto
    {
        // Sayfalama (Varsayılan değerleri atıyoruz)
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Arama (Başlıkta veya spot metninde kelime arama)
        public string? SearchTerm { get; set; }

        // Kategori / Domain Filtresi
        public int? DomainId { get; set; }

        // Tarih Aralığı Filtreleri
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Sıralama (True ise en yeni haberler en üstte)
        public bool IsDescending { get; set; } = true;
    }
}