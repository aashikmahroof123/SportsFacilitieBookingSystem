namespace SportsFacilitiesBookingSystem.Models
{
    public class FacilitySport
    {
        public int FacilitySportID { get; set; }

        public int FacilityID { get; set; }

        public int SportID { get; set; }

        public virtual Facility Facility { get; set; }

        public virtual Sport Sport { get; set; }
    }
}