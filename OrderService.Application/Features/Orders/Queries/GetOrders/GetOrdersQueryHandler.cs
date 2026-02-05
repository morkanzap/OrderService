public class GetOrdersQueryHandler : IQueryHandler<GetOrdersQuery, List<OrderResponseDto>>
{
    private readonly IReadOrderRepository _repository;

    public GetOrdersQueryHandler(IReadOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderResponseDto>> Handle(
        GetOrdersQuery request,
        CancellationToken ct)
    {
        return await _repository.GetOrdersAsync(ct);
    }
}
