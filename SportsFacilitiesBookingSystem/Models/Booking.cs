using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BookingID { get; set; }

        public DateTime? BookingDate { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public string BookingStatus { get; set; }

        public decimal? TotalAmount { get; set; }

        public int? MemberID { get; set; }

        public int? FacilityID { get; set; }

        public virtual Member Member { get; set; }

        public virtual Facility Facility { get; set; }
    }
}