using OrderService.Domain.Entities;
using OrderService.Infrastructure.Persistence.Context;

public static class CustomerSeed
{
    public static void Seed(AppDbContext context)
    {
        if (context.Customers.Any())
            return;

        context.Customers.Add(
            new Customer(
                "Cliente Padrão",
                "cliente@default.com",
                "11999999999"
            )
        );

        context.SaveChanges();
    }
}
