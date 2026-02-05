using OrderService.Domain.Entities;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
}
