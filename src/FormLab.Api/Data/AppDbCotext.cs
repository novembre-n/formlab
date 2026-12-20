using Microsoft.EntityFrameworkCore;

namespace FormLab.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Profile>(profile =>
         {
             profile.Property(p => p.Email).UseCollation("NOCASE");
             profile.HasIndex(p => p.Email).IsUnique();
         });
    }
}
