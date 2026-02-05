using MediatR;
using OrderService.Domain.Entities;

public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand>
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;

    public CreateOrderCommandHandler(
        IOrderRepository orders,
        IProductRepository products,
        ICustomerRepository customers)
    {
        _orders = orders;
        _products = products;
        _customers = customers;
    }

    public async Task<Unit> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var customer = await _customers.GetDefaultAsync();
        var order = new Order(customer.Id);

        foreach (var item in request.Items)
        {
            var product = await _products.GetByIdAsync(item.ProductId)
                ?? throw new NotFoundException("Product", item.ProductId);

            order.AddItem(product, item.Quantity);
        }

        await _orders.AddAsync(order);

        return Unit.Value;
    }
}
