using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsFacilitiesBookingSystem.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ReviewID { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }

        public string Comment { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReviewDate { get; set; }

        public int? MemberID { get; set; }

        public int? FacilityID { get; set; }

        public virtual Member Member { get; set; }

        public virtual Facility Facility { get; set; }
    }
}