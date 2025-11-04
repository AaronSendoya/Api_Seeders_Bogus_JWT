using Bogus;
using myapi.Models.Data;
using myapi.Models.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace myapi.Application.Seeding
{
    public static class ProductSeeder
    {
        public static async Task SeedProductsAsync(MyDBContext dbContext, int minProducts = 30, CancellationToken ct = default)
        {
            // Si ya hay productos, no hace nada
            var existingCount = await dbContext.Products.CountAsync(ct);
            if (existingCount > 0)
            {
                return;
            }

            // Faker 
            var faker = new Faker<Product>("es")
                .RuleFor(p => p.Id, f => Guid.NewGuid())
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Price, f => Math.Round(f.Random.Decimal(5m, 500m), 2))
                .RuleFor(p => p.Stock, f => f.Random.Int(0, 200))
                .RuleFor(p => p.CreatedAt, f => f.Date.Past(1, DateTime.UtcNow));

            var products = faker.Generate(minProducts);

            await dbContext.Products.AddRangeAsync(products, ct);
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
