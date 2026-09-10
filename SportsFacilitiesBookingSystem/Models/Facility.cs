using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Facility
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FacilityID { get; set; }

        public string FacilityName { get; set; }

        public string FacilityType { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }

        public int? Capacity { get; set; }

        public decimal? PricePerHour { get; set; }

        public TimeSpan? OpeningTime { get; set; }

        public TimeSpan? ClosingTime { get; set; }

        public string Status { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }

        public virtual ICollection<Review> Reviews { get; set; }

        public virtual ICollection<FacilitySport> FacilitySports { get; set; }

        public virtual ICollection<Event> Events { get; set; }

        public Facility()
        {
            Bookings = new List<Booking>();
            Reviews = new List<Review>();
            FacilitySports = new List<FacilitySport>();
            Events = new List<Event>();
        }
    }
}