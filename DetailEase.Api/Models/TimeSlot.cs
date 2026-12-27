using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DetailEase.Api.Models
{
    [Table("TimeSlots", Schema = "dbo")]
    public class TimeSlot
    {
        [Key]
        [Column("slot_id")]
        public int TimeSlotId { get; set; }

        [Column("slot_date")]
        public DateTime SlotDate { get; set; }

        [Column("start_time")]
        public string StartTime { get; set; } = string.Empty;

        [Column("end_time")]
        public string EndTime { get; set; } = string.Empty;

        [Column("is_available")]
        public bool IsAvailable { get; set; } = true;
    }
}