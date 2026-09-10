using System;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Event
    {
        public int EventID { get; set; }

        public string EventName { get; set; }

        public string Description { get; set; }

        public DateTime? EventDate { get; set; }

        public TimeSpan? StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public string Location { get; set; }

        public int? MaximumParticipants { get; set; }

        public decimal? RegistrationFee { get; set; }

        public string Status { get; set; }

        public int? SportID { get; set; }

        public int? FacilityID { get; set; }

        public virtual Sport Sport { get; set; }

        public virtual Facility Facility { get; set; }
    }
}