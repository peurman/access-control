using AccessControl.Api.Features.Buildings;
using AccessControl.Api.Features.Residents;
using Bogus;
using Bogus.Extensions;
using Microsoft.EntityFrameworkCore;
using Person = AccessControl.Api.Features.Residents.Person;

namespace AccessControl.Api.Infrastructure.Data.Seeding;

/// <summary>
/// Generates deterministic demo data: 3 buildings × 100 units with owners and tenants.
/// A fixed random seed and reference date make every run produce the same people and dates.
/// </summary>
public static class DataSeeder
{
    private const int RandomSeed = 20261211;
    private const int Floors = 25;
    private static readonly string[] UnitLetters = ["A", "B", "C", "D"];
    private static readonly DateOnly ReferenceDate = new(2026, 12, 1);

    public static void Seed(DbContext context)
    {
        if (context.Set<Building>().Any()) return;

        context.Set<Building>().AddRange(Generate());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Set<Building>().AnyAsync(cancellationToken)) return;

        context.Set<Building>().AddRange(Generate());
        await context.SaveChangesAsync(cancellationToken);
    }

    private static List<Building> Generate()
    {
        var faker = new Faker("es") { Random = new Randomizer(RandomSeed) };
        var people = new PersonFactory(faker);
        var investors = new List<Person>();

        List<Building> buildings =
        [
            new() { Name = "Ocean Tower", Address = faker.Address.StreetAddress(), City = "Mar del Plata" },
            new() { Name = "Harbor View Residences", Address = faker.Address.StreetAddress(), City = "Mar del Plata" },
            new() { Name = "Park Lofts", Address = faker.Address.StreetAddress(), City = "Buenos Aires" },
        ];

        foreach (var building in buildings)
        {
            for (var floor = 1; floor <= Floors; floor++)
            {
                foreach (var letter in UnitLetters)
                {
                    var unit = new Unit { Floor = floor, Number = $"{floor}{letter}" };
                    AddOwners(unit, faker, people, investors);
                    AddTenancies(unit, faker, people);
                    building.Units.Add(unit);
                }
            }
        }

        return buildings;
    }

    private static void AddOwners(Unit unit, Faker faker, PersonFactory people, List<Person> investors)
    {
        var since = ReferenceDate.AddDays(-faker.Random.Int(30, 365 * 15));

        // ~15% of units belong to an investor who already owns another unit.
        if (investors.Count > 0 && faker.Random.Bool(0.15f))
        {
            unit.Ownerships.Add(new Ownership { Person = faker.PickRandom(investors), Since = since, Percentage = 100 });
            return;
        }

        // ~25% of units have two co-owners who split ownership 50/50.
        var ownerCount = faker.Random.Bool(0.25f) ? 2 : 1;
        for (var i = 0; i < ownerCount; i++)
        {
            var owner = people.Create();
            unit.Ownerships.Add(new Ownership { Person = owner, Since = since, Percentage = 100m / ownerCount });

            if (faker.Random.Bool(0.2f)) investors.Add(owner);
        }
    }

    private static void AddTenancies(Unit unit, Faker faker, PersonFactory people)
    {
        // ~25% of units have a finished tenancy, so there is history to query.
        if (faker.Random.Bool(0.25f))
        {
            var start = ReferenceDate.AddMonths(-faker.Random.Int(36, 72));
            AddTenants(unit, faker, people, start, start.AddYears(2));
        }

        // ~40% of units are currently rented (2-year leases that have not ended yet).
        if (faker.Random.Bool(0.4f))
        {
            var start = ReferenceDate.AddMonths(-faker.Random.Int(0, 23));
            AddTenants(unit, faker, people, start, start.AddYears(2));
        }
    }

    private static void AddTenants(Unit unit, Faker faker, PersonFactory people, DateOnly start, DateOnly end)
    {
        var tenantCount = faker.Random.Int(1, 3);
        for (var i = 0; i < tenantCount; i++)
        {
            unit.Tenancies.Add(new Tenancy { Person = people.Create(), StartDate = start, EndDate = end });
        }
    }

    /// <summary>Creates people with unique document numbers and emails.</summary>
    private sealed class PersonFactory(Faker faker)
    {
        private readonly HashSet<string> _documentNumbers = [];
        private int _created;

        public Person Create()
        {
            _created++;
            var firstName = faker.Name.FirstName();
            var lastName = faker.Name.LastName();

            string documentNumber;
            do
            {
                documentNumber = faker.Random.Int(10_000_000, 45_000_000).ToString();
            } while (!_documentNumbers.Add(documentNumber));

            var emailUser = $"{firstName}.{lastName}.{_created}"
                .RemoveDiacritics()
                .Replace(" ", string.Empty)
                .ToLowerInvariant();

            return new Person
            {
                FirstName = firstName,
                LastName = lastName,
                DocumentNumber = documentNumber,
                Email = $"{emailUser}@example.com",
                Phone = faker.Phone.PhoneNumber("223 ###-####"),
            };
        }
    }
}