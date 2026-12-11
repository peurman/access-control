using AccessControl.Api.Features.Buildings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccessControl.Api.Features.Residents;

public class Ownership
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public Guid UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public DateOnly Since { get; set; }
    public decimal Percentage { get; set; } // 0-100
}

public class OwnershipConfiguration : IEntityTypeConfiguration<Ownership>
{
    public void Configure(EntityTypeBuilder<Ownership> builder)
    {
        builder.Property(o => o.Percentage).HasPrecision(5, 2);

        builder.HasOne(o => o.Unit)
            .WithMany(u => u.Ownerships)
            .HasForeignKey(o => o.UnitId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Person)
            .WithMany(p => p.Ownerships)
            .HasForeignKey(o => o.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(o => new { o.UnitId, o.PersonId }).IsUnique();
    }
}