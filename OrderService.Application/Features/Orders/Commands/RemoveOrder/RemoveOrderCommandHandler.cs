using MediatR;

public class RemoveOrderCommandHandler : ICommandHandler<RemoveOrderCommand>
{
    private readonly IOrderRepository _orders;

    public RemoveOrderCommandHandler(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<Unit> Handle(RemoveOrderCommand request, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(request.OrderId);

        if (order == null)
            throw new Exception("Order not found");

        await _orders.RemoveAsync(order);

        return Unit.Value;
    }
}
