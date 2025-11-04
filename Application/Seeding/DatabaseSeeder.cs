using Bogus;
using Microsoft.EntityFrameworkCore;
using myapi.Models.Domain.Entities;

namespace myapi.Application.Seeding
{

    public static class DatabaseSeeder
    {



        public class Options
        {
            public bool Reset { get; set; } = false; // true = limpia tablas y repuebla
            public int RandomSeed { get; set; } = 123;
            public int Users { get; set; } = 200;
            public int Authors { get; set; } = 50;
            public int Books { get; set; } = 500;
            public int Orders { get; set; } = 300;
        }

        public static async Task SeedAsync(DbContext dbContext, Options? opts = null, CancellationToken ct = default)
        {
            // Usa tu MyDBContext ya registrado en DI, entra como DbContext
            opts ??= new Options();

            await dbContext.Database.MigrateAsync(ct);

            if (opts.Reset)
                await ResetAsync(dbContext, ct);

            // Si ya hay datos, no dupliques
            bool hasUsers = await dbContext.Set<User>().AnyAsync(ct);
            bool hasAuthors = await dbContext.Set<Author>().AnyAsync(ct);
            bool hasBooks = await dbContext.Set<Book>().AnyAsync(ct);
            bool hasOrders = await dbContext.Set<Order>().AnyAsync(ct);

            if (hasUsers && hasAuthors && hasBooks && hasOrders)
                return;

            Randomizer.Seed = new Random(opts.RandomSeed);

            // ---------- Users ----------
            var emailSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var cities = new[] { "Santa Cruz", "Cochabamba", "La Paz", "Tarija", "Oruro", "Potosí", "Sucre" };

            var userFaker = new Faker<User>("es")
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.Email, f =>
                {
                    string email;
                    int attempts = 0;
                    do
                    {
                        email = f.Internet.Email().ToLowerInvariant();
                        attempts++;
                    } while (!emailSet.Add(email) && attempts < 10);

                    if (attempts >= 10)
                    {
                        email = $"{f.Internet.UserName()}.{f.Random.AlphaNumeric(6)}@example.com".ToLowerInvariant();
                        emailSet.Add(email);
                    }
                    return email;
                })
                .RuleFor(u => u.DateOfBirth, f => f.Date.Past(40, DateTime.UtcNow.AddYears(-18)))
                .RuleFor(u => u.IsActive, f => f.Random.Bool(0.8f))
                .RuleFor(u => u.City, f => f.PickRandom(cities));

            var users = userFaker.Generate(opts.Users);
            await dbContext.Set<User>().AddRangeAsync(users, ct);
            await dbContext.SaveChangesAsync(ct);

            // ---------- Authors ----------
            var authorFaker = new Faker<Author>("es")
                .RuleFor(a => a.Name, f => f.Name.FullName())
                .RuleFor(a => a.Country, f => f.Address.Country());

            var authors = authorFaker.Generate(opts.Authors);
            await dbContext.Set<Author>().AddRangeAsync(authors, ct);
            await dbContext.SaveChangesAsync(ct);

            // ---------- Books ----------
            var isbnSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string NewIsbn(Faker f)
            {
                string raw;
                int attempts = 0;
                do
                {
                    raw = "978" + f.Random.Number(100_000_000, 999_999_999).ToString();
                    attempts++;
                } while (!isbnSet.Add(raw) && attempts < 10);

                if (attempts >= 10)
                {
                    raw = "979" + f.Random.Number(100_000_000, 999_999_999);
                    isbnSet.Add(raw);
                }
                return raw;
            }

            var bookFaker = new Faker<Book>("es")
                .RuleFor(b => b.Title, f => f.Lorem.Sentence(3, 2))
                .RuleFor(b => b.ISBN, f => NewIsbn(f))
                .RuleFor(b => b.Price, f => Math.Round(f.Random.Decimal(5m, 120m), 2))
                .RuleFor(b => b.AuthorId, f => f.PickRandom(authors).Id)
                .RuleFor(b => b.PublishedAt, f =>
                    f.Random.Bool(0.92f) ? f.Date.Past(15, DateTime.UtcNow)
                                         : f.Date.Soon(30, DateTime.UtcNow) // caso inválido intencional
                );

            var books = bookFaker.Generate(opts.Books);
            await dbContext.Set<Book>().AddRangeAsync(books, ct);
            await dbContext.SaveChangesAsync(ct);

            // ---------- Orders + Items ----------
            var bookIds = books.Select(b => b.Id).ToList();
            var userIds = users.Select(u => u.Id).ToList();

            var orders = new List<Order>();
            var items = new List<OrderItem>();
            var fgen = new Faker("es");

            for (int i = 0; i < opts.Orders; i++)
            {
                var order = new Order
                {
                    UserId = fgen.PickRandom(userIds),
                    OrderDate = fgen.Date.Between(DateTime.UtcNow.AddYears(-2), DateTime.UtcNow)
                };

                int itemCount = fgen.Random.Int(1, 5);
                var pickedBooks = fgen.Random.ListItems(bookIds, itemCount).Distinct().ToList();

                decimal total = 0m;
                foreach (var bkId in pickedBooks)
                {
                    var book = books.First(b => b.Id == bkId);
                    int qty = fgen.Random.Int(1, 3);

                    var it = new OrderItem
                    {
                        Order = order,
                        BookId = bkId,
                        Quantity = qty,
                        UnitPrice = book.Price
                    };

                    total += it.UnitPrice * qty;
                    items.Add(it);
                }

                order.Total = Math.Round(total, 2);
                orders.Add(order);
            }

            await dbContext.Set<Order>().AddRangeAsync(orders, ct);
            await dbContext.Set<OrderItem>().AddRangeAsync(items, ct);
            await dbContext.SaveChangesAsync(ct);
        }

        private static async Task ResetAsync(DbContext dbContext, CancellationToken ct)
        {
            // Borrar respetando FKs
            await dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [OrderItems];", ct);
            await dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Orders];", ct);
            await dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Books];", ct);
            await dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Authors];", ct);
            await dbContext.Database.ExecuteSqlRawAsync("DELETE FROM [Users];", ct);
        }
    }
}
