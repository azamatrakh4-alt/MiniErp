using Microsoft.EntityFrameworkCore;
using MiniErp.Core.Catalogs;

namespace MiniErp.Data;

public class AppDbContext : DbContext
{
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Port=5432;Database=minierp;Username=minierp;Password=minierp");
    }
}