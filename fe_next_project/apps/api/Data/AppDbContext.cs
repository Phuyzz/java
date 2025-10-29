using Microsoft.EntityFrameworkCore;
using MathBridge.Api.Models;

namespace MathBridge.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
        public DbSet<User> Users => Set<User>();
        public DbSet<Tutor> Tutors => Set<Tutor>();
        public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(x => x.Email).IsUnique();
            b.Entity<ScheduleSlot>().HasIndex(x => new { x.TutorId, x.StartUtc });
        }
    }
}
