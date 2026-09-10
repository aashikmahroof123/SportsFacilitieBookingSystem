
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Payment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PaymentID { get; set; }

        [Required]
        public int BookingID { get; set; }

        public DateTime? PaymentDate { get; set; }

        public decimal? Amount { get; set; }

        public string PaymentStatus { get; set; }

        public int? PaymentMethodID { get; set; }

        public virtual Booking Booking { get; set; }

        public virtual PaymentMethod PaymentMethod { get; set; }
    }
}

