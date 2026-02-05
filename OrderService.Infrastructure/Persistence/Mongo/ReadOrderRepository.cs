using MongoDB.Driver;
using System.Linq;

public class ReadOrderRepository : IReadOrderRepository
{
    private readonly MongoContext _context;

    public ReadOrderRepository(MongoContext context)
    {
        _context = context;
    }

    public async Task<List<OrderResponseDto>> GetOrdersAsync(CancellationToken ct)
    {
        return await _context.Orders
            .Find(_ => true)
            .Project(o => new OrderResponseDto(
                o.OrderId,
                o.OrderDate,
                o.Status,
                o.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.ProductName,
                    i.Quantity,
                    i.UnitPrice
                )).ToList()
            ))
            .ToListAsync(ct);
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int orderId,CancellationToken ct)
    {
        return await _context.Orders
            .Find(o => o.Id == orderId)
            .Project(o => new OrderResponseDto(
                o.Id,
                o.OrderDate,
                o.Status,
                 o.Items.Select(i => new OrderItemDto(
                    i.ProductId,
                    i.ProductName,
                    i.Quantity,
                    i.UnitPrice
                )).ToList()
            ))
            .FirstOrDefaultAsync(ct);
    }
}
