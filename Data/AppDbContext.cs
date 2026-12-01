using Microsoft.EntityFrameworkCore;
using url_shortener.Models;

namespace url_shortener.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Url> Urls => Set<Url>();
}
