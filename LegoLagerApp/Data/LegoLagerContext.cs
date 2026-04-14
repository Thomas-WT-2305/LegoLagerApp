using LegoLagerApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LegoLagerApp.Data;

public class LegoLagerContext : DbContext
{
    public LegoLagerContext()
    {
    }

    public LegoLagerContext(DbContextOptions<LegoLagerContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Orders> Orders { get; set; }
    public DbSet<Sales> Sales { get; set; }
}