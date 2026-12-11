using AccessControl.Api.Features.Buildings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccessControl.Api.Features.Residents;

public class Tenancy
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public Guid UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; } // null = open-ended
}

public class TenancyConfiguration : IEntityTypeConfiguration<Tenancy>
{
    public void Configure(EntityTypeBuilder<Tenancy> builder)
    {
        builder.HasOne(t => t.Unit)
            .WithMany(u => u.Tenancies)
            .HasForeignKey(t => t.UnitId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.Person)
            .WithMany(p => p.Tenancies)
            .HasForeignKey(t => t.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.UnitId, t.StartDate });
    }
}