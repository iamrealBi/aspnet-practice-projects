using Microsoft.EntityFrameworkCore;
using NhatKyApp.Models;

namespace NhatKyApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<BaiVan> BaiVans { get; set; }
}
