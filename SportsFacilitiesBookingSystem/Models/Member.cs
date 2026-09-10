using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SportsFacilitiesBookingSystem.Models
{
    
    public class Member
           
    {   

        [Key]
        public int MemberID { get; set; }

        [Required]
        public string FirstName { get; set; }

        
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        [Required]
        public string Password { get; set; }

        public virtual ICollection<Booking> Bookings { get; set; }

        public virtual ICollection<Review> Reviews { get; set; }

        public virtual ICollection<MemberSport> MemberSports { get; set; }
        public Member()
        {
            Bookings = new List<Booking>();
            MemberSports = new List<MemberSport>();
            Reviews = new List<Review>();
        }
    }
}
