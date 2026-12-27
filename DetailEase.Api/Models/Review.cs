namespace DetailEase.Api.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        public int CustomerId { get; set; }

        public int BookingId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        public bool IsApproved { get; set; } = false;
    }
}