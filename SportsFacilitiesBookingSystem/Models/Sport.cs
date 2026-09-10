using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Sport
    {
        [Key]
        public int SportID { get; set; }

        [Required]
        public string SportName { get; set; }

        public virtual ICollection<MemberSport> MemberSports { get; set; }
        public virtual ICollection<FacilitySport> FacilitySports { get; set; }

        public virtual ICollection<Event> Events { get; set; }

        public Sport()
        {
            MemberSports = new List<MemberSport>();
            FacilitySports = new List<FacilitySport>();
            Events = new List<Event>();
        }
    }
}