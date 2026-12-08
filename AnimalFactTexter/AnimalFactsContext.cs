using Microsoft.EntityFrameworkCore;

namespace AnimalFactTexter;

public class AnimalFactsContext : DbContext
{
    public AnimalFactsContext(DbContextOptions<AnimalFactsContext> options)
        : base(options) { }

    public DbSet<Fact> Facts => Set<Fact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fact>(entity =>
        {
            entity.Property(f => f.Text).IsRequired().HasMaxLength(200);
            entity.Property(f => f.Category).IsRequired().HasMaxLength(50);
            entity.HasIndex(f => f.Text).IsUnique();   // no duplicate facts
            entity.HasIndex(f => f.SeenAt);
        });
    }
}