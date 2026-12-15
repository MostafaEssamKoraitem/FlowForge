using Microsoft.EntityFrameworkCore;

public sealed class DemoContext(DbContextOptions<DemoContext> options) : DbContext(options)
{
    public DbSet<DemoRecord> Records => Set<DemoRecord>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var entity = model.Entity<DemoRecord>();
        entity.ToTable("Definitions", "demo");
        entity.Property(row => row.Code).HasMaxLength(120).IsRequired();
    }
}

public sealed class DemoRecord
{
    public long Id { get; set; }
    public required string Code { get; set; }
}
