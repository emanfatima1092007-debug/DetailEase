using Microsoft.EntityFrameworkCore;
using DetailEase.Api.Models;

namespace DetailEase.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; } = null!;

        public DbSet<PendingCustomerRegistration> PendingCustomerRegistrations { get; set; } = null!;

        public DbSet<Vehicle> Vehicles { get; set; } = null!;

        public DbSet<Service> Services { get; set; } = null!;

        public DbSet<Package> Packages { get; set; } = null!;

        public DbSet<Booking> Bookings { get; set; } = null!;

        public DbSet<BookingService> BookingServices { get; set; } = null!;

        public DbSet<PackageService> PackageServices { get; set; } = null!;

        public DbSet<Review> Reviews { get; set; } = null!;

        public DbSet<TimeSlot> TimeSlots { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().ToTable("Users", "dbo");

            modelBuilder.Entity<PendingCustomerRegistration>()
                .ToTable("PendingCustomerRegistrations", "dbo");

            modelBuilder.Entity<Vehicle>().ToTable("Vehicles", "dbo");

            modelBuilder.Entity<Booking>().ToTable("Bookings", "dbo");

            modelBuilder.Entity<TimeSlot>().ToTable("TimeSlots", "dbo");
        }
    }
}