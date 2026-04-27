using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;

namespace TrailA.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>o):base(o)
        {
        
        }
        public DbSet<User> UserS { get; set; }
        public DbSet<Driver> DriverS { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Ride> RideS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(s=>s.Drivers)
                .WithOne(s=>s.user)
                .HasForeignKey(s=>s.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);
   
            modelBuilder.Entity<User>()
                .HasMany(s => s.VehicleTypes)
                .WithOne(s => s.Users)
                .HasForeignKey(s => s.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasMany(s => s.Rides)
                .WithOne(s => s.Users)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Driver>()
                .HasMany(s=>s.Rides)
                .WithOne(s=>s.Driver)
                .HasForeignKey(s=>s.DriverId)
                .OnDelete(DeleteBehavior.NoAction);
      
            modelBuilder.Entity<VehicleType>()
                .HasMany(s=>s.Rides)
                .WithOne(s=>s.VehicleTypes)
                .HasForeignKey(s=>s.VehicleTypeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
