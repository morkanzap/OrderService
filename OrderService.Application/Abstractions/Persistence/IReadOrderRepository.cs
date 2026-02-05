public interface IReadOrderRepository
{
    Task<List<OrderResponseDto>> GetOrdersAsync(CancellationToken ct);
    Task<OrderResponseDto?> GetByIdAsync(int orderId, CancellationToken cancellationToken);
}
