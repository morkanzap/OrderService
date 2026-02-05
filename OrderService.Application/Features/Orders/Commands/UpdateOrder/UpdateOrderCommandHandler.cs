using MediatR;

public class UpdateOrderCommandHandler : ICommandHandler<UpdateOrderCommand>
{
    private readonly IOrderRepository _orderRepository;

    public UpdateOrderCommandHandler(IOrderRepository orders)
    {
        _orderRepository = orders;
    }

    public async Task<Unit> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId);

        if (order == null)
            throw new Exception("Order not found");

        order.UpdateStatus(request.Status);

        await _orderRepository.UpdateAsync(order);

        return Unit.Value;
    }
}
