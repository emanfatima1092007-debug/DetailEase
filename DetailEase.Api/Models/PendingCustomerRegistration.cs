using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DetailEase.Api.Models
{
    [Table("PendingCustomerRegistrations", Schema = "dbo")]
    public class PendingCustomerRegistration
    {
        [Key]
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public string OtpHash { get; set; } = string.Empty;

        public DateTime OtpExpiry { get; set; }

        public DateTime LastOtpSentAt { get; set; }

        public int FailedAttempts { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}