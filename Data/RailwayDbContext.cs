using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RailWayManager.Models;

namespace RailWayManager.Data
{
    public class RailwayDbContext : IdentityDbContext<User>
    {
        public RailwayDbContext(DbContextOptions<RailwayDbContext> options) : base(options)
        {
        }

        public DbSet<Train> TrainTable { get; set; }
        public DbSet<Passenger> PassengerTable { get; set; }
        public DbSet<Booking> BookingTable { get; set; }
        public DbSet<Payment> PaymentTable { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            
            // Unique Email for User.
            builder.Entity<User>()
                   .HasIndex(u => u.Email)
                   .IsUnique();
        }
    }
}
