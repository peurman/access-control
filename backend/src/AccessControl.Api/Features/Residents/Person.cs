using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccessControl.Api.Features.Residents;

public class Person
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string DocumentNumber { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }

    public List<Ownership> Ownerships { get; } = [];
    public List<Tenancy> Tenancies { get; } = [];
}

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.Property(p => p.FirstName).HasMaxLength(100);
        builder.Property(p => p.LastName).HasMaxLength(100);
        builder.Property(p => p.DocumentNumber).HasMaxLength(20);
        builder.Property(p => p.Email).HasMaxLength(200);
        builder.Property(p => p.Phone).HasMaxLength(30);

        builder.HasIndex(p => p.DocumentNumber).IsUnique();
        builder.HasIndex(p => p.Email).IsUnique();
        builder.HasIndex(p => new { p.LastName, p.FirstName }); // name search
    }
}