public class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderResponseDto?>
{
    private readonly IReadOrderRepository _repository;

    public GetOrderByIdQueryHandler(IReadOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderResponseDto?> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        return await _repository.GetByIdAsync(request.OrderId, ct);
    }
}
