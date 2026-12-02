using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TemperaturStyring.Models;

public class ThermometerDbContext : IdentityDbContext<ApplicationUser>
{
    public ThermometerDbContext(
        DbContextOptions<ThermometerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Thermometer> Thermometers => Set<Thermometer>();
    public DbSet<Heater> Heaters => Set<Heater>();
    public DbSet<Window> Windows => Set<Window>();
    public DbSet<Room> Rooms => Set<Room>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.Thermometer)
            .WithOne()
            .HasForeignKey<Thermometer>(t => t.RoomId);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.Heater)
            .WithOne()
            .HasForeignKey<Heater>(h => h.RoomId);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.Window)
            .WithOne()
            .HasForeignKey<Window>(w => w.RoomId);
    }

    public DbSet<TemperatureReading> TemperatureReadings => Set<TemperatureReading>();
}