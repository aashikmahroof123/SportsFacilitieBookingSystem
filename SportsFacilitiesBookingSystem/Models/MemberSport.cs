using System.ComponentModel.DataAnnotations;

namespace SportsFacilitiesBookingSystem.Models
{
    public class MemberSport
    {
        [Key]
        public int MemberSportID { get; set; }

        public int? MemberID { get; set; }

        public int? SportID { get; set; }

        public virtual Member Member { get; set; }

        public virtual Sport Sport { get; set; }
    }
}