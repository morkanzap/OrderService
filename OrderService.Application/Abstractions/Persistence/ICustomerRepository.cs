using OrderService.Domain.Entities;

public interface ICustomerRepository
{
    Task<Customer?> GetDefaultAsync();
}
