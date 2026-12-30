using Microsoft.EntityFrameworkCore;
using QuantAI.Domain.Entities;

namespace QuantAI.Infrastructure.Persistence;

public sealed class QuantAiDbContext(DbContextOptions<QuantAiDbContext> options)
    : DbContext(options)
{
    public DbSet<Instrument> Instruments => Set<Instrument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instrument>(entity =>
        {
            entity.ToTable("Instruments", "trading");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.AssetClass).HasMaxLength(32).IsRequired();
            entity.Property(x => x.Exchange).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(8).IsRequired();
            entity.HasIndex(x => new { x.Symbol, x.Exchange }).IsUnique();
        });
    }
}
