using MediaLibrary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<MediaItem>().Property(m => m.Title).HasMaxLength(200);
        b.Entity<MediaItem>().Property(m => m.Type).HasConversion<string>();
        b.Entity<Genre>().HasIndex(g => g.Name).IsUnique();
    }
}
