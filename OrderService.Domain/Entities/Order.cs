using OrderService.Domain.Entities;
using OrderService.Domain.Exceptions;
using OrderService.Domain.Util;

public class Order
{
    public int Id { get; private set; }
    public int CustomerId { get; private set; }
    public DateTime OrderDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { } // EF

    public Order(int customerId)
    {
        CustomerId = customerId;
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Created;
        TotalAmount = 0m;
    }

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        var item = new OrderItem(
            product.Id,
            product.Name,
            quantity,
            product.Price
        );

        _items.Add(item);
        TotalAmount += item.TotalPrice;
    }

    public void UpdateStatus(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Status cannot be empty.");

        switch (value)
        {
            case OrderStatus.Created:
            case OrderStatus.Paid:
            case OrderStatus.Cancelled:
            case OrderStatus.Removed:
                Status = value;
                break;

            default:
                throw new DomainException("Invalid status.");
        }
    }
}
