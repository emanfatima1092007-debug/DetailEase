using System.ComponentModel.DataAnnotations.Schema;

namespace DetailEase.Api.Models
{
    [Table("services", Schema = "dbo")]
    public class Service
    {
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("service_name")]
        public string ServiceName { get; set; } = string.Empty;

        [Column("category")]
        public string Category { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("keywords")]
        public string? Keywords { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("duration_minutes")]
        public int DurationMinutes { get; set; }

        [Column("is_active")]
        public bool? IsAvailable { get; set; } = true;
    }
}