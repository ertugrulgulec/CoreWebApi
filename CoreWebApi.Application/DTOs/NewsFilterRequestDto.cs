using System;
using System.Collections.Generic;
using System.Text;

namespace CoreWebApi.Application.DTOs
{
    public class NewsFilterRequestDto
    {
        // Sayfalama parametreleri (Varsayılan: Page 1, PageSize 10)
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Arama filtresi (Başlık ve spot metni arama)
        public string? SearchTerm { get; set; }

        // Kategori / Domain filtresi
        public int? DomainId { get; set; }

        // Tarih aralığı filtreleri
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Sıralama yönü (true ise yeniden eskiye, false ise eskiden yeniye)
        public bool IsDescending { get; set; } = true;
    }
}