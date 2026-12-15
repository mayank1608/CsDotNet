using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Models;

namespace PropertyManagementAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Property> Properties { get; set; }
    public DbSet<Lease> Leases { get; set; }
}
