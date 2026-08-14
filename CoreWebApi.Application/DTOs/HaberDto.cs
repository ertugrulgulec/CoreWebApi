namespace CoreWebApi.Application.DTOs
{
    public class HaberDto
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string Ozet { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public string Kategori { get; set; } = "Gündem";
        public string Kaynak { get; set; } = "Web Crawler";
        public string? GorselUrl { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool MansetMi { get; set; }
        public string OkumaSuresi { get; set; } = "3 dk";
        public int OkunmaSayisi { get; set; } = 1000;
    }
}
