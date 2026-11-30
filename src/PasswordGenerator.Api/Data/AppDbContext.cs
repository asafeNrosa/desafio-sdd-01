using Microsoft.EntityFrameworkCore;

namespace PasswordGenerator.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PasswordEntry> PasswordEntries => Set<PasswordEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PasswordEntry>(entity =>
        {
            entity.HasKey(entry => entry.Id);
            entity.Property(entry => entry.Value).IsRequired().HasMaxLength(64);
            entity.Property(entry => entry.CreatedAtUtc).IsRequired();
        });
    }
}
