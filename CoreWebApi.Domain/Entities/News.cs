using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoreWebApi.Domain.Entities
{
    [Table("news")]
    public class News
    {
        [Key]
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
