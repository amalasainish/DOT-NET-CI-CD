using Microsoft.EntityFrameworkCore;
using TaxiBookingSystem.Domain.Entities;

namespace TaxiBookingSystem.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
    {
    }

    public DbSet<Ride> Rides => Set<Ride>();
    public DbSet<User> Users => Set<User>();
    public DbSet<DriverAvailability> DriverAvailability => Set<DriverAvailability>();
}
