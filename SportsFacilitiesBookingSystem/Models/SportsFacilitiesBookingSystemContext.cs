using System.Data.Entity;

namespace SportsFacilitiesBookingSystem.Models
{
    public class SportsFacilitiesBookingSystemContext : DbContext
    {
        public SportsFacilitiesBookingSystemContext()
            : base("name=SportsFacilitiesBookingSystem")
        {
            Database.SetInitializer<SportsFacilitiesBookingSystemContext>(null);
        }

        public DbSet<Member> Members { get; set; }

        public DbSet<Sport> Sports { get; set; }

        public DbSet<Facility> Facilities { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<MemberSport> MemberSports { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        public DbSet<FacilitySport> FacilitySports { get; set; }

        public DbSet<Event> Events { get; set; }

        public DbSet<Inquiry> Inquiries { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>().ToTable("MEMBER");

            modelBuilder.Entity<Sport>().ToTable("SPORT");

            modelBuilder.Entity<Facility>().ToTable("FACILITY");

            modelBuilder.Entity<Booking>().ToTable("BOOKING");

            modelBuilder.Entity<MemberSport>().ToTable("MEMBERSPORT");

            modelBuilder.Entity<Review>().ToTable("REVIEW");

            modelBuilder.Entity<Payment>().ToTable("PAYMENT");

            modelBuilder.Entity<PaymentMethod>().ToTable("PAYMENTMETHOD");

            modelBuilder.Entity<FacilitySport>().ToTable("FACILITYSPORT");

            modelBuilder.Entity<Event>().ToTable("EVENT");

            modelBuilder.Entity<Inquiry>().ToTable("INQUIRY");

            base.OnModelCreating(modelBuilder);
        }
    }
}