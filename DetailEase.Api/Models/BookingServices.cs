using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DetailEase.Api.Models
{
    [Table("BookingServices", Schema = "dbo")]
    public class BookingService
    {
        [Key]
        [Column("booking_service_id")]
        public int BookingServiceId { get; set; }

        [Column("booking_id")]
        public int BookingId { get; set; }

        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("price_at_booking")]
        public decimal PriceAtBooking { get; set; }
    }
}