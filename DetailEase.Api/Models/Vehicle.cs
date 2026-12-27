using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DetailEase.Api.Models
{
    [Table("Vehicles", Schema = "dbo")]
    public class Vehicle
    {
        [Key]
        [Column("vehicle_id")]
        public int VehicleId { get; set; }

        [Column("user_id")]
        public int CustomerId { get; set; }

        [Column("make")]
        public string Make { get; set; } = string.Empty;

        [Column("model")]
        public string Model { get; set; } = string.Empty;

        [Column("model_year")]
        public int? ModelYear { get; set; }

        [Column("plate_no")]
        public string PlateNo { get; set; } = string.Empty;

        [Column("vehicle_type")]
        public string? VehicleType { get; set; }
    }
}