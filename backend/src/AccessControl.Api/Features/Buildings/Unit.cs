using AccessControl.Api.Features.Residents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccessControl.Api.Features.Buildings;

public class Unit
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public Guid BuildingId { get; set; }
    public Building Building { get; set; } = null!;

    public int Floor { get; set; }
    public required string Number { get; set; } // e.g. "12B"

    public List<Ownership> Ownerships { get; } = [];
    public List<Tenancy> Tenancies { get; } = [];
}

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.Property(u => u.Number).HasMaxLength(10);

        builder.HasOne(u => u.Building)
            .WithMany(b => b.Units)
            .HasForeignKey(u => u.BuildingId)
            .OnDelete(DeleteBehavior.Cascade);

        // The same unit number cannot repeat inside a building.
        builder.HasIndex(u => new { u.BuildingId, u.Number }).IsUnique();
    }
}