using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence.Context;

namespace OrderService.Infrastructure.Persistence.Seeds
{
    public static class ProductSeed
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Products.Any())
                return;

            context.Products.AddRange(
                new Product("Produto A", 100m),
                new Product("Produto B", 150m),
                new Product("Produto C", 200m)
            );

            context.SaveChanges();
        }
    }
}
